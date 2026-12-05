using Beat_Legend.Modeles;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Maui.Storage;

namespace Beat_Legend.Services;

public record UserDto(Guid Id, string Username, string? DisplayName, int Balance);
public record TokenResponse(string AccessToken,
    string? RefreshToken,
    int ExpiresIn,
    UserDto? User);

public record PositionDto(
    string Id,
    string State,
    decimal AcquisitionCost,
    Carte Card,
    decimal CurrentValue,
    decimal Performance);

public record PortfolioResponse(
    decimal Balance,
    string? Currency,
    List<PositionDto> Positions,
    decimal AcquisitionCost,
    decimal CurrentValue,
    decimal Performance);

public record OffreDto(string Id, decimal Price, string Status, string CopyId, string CardId, string Seller);
public record OffresReponse(string CardId, List<OffreDto> Items);



public sealed class ServiceApi
{

    public static ServiceApi Instance { get; } = new();

    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api-cartes-g1.fldsio.com/")
    };
    private string _username = "";
    private List<Carte>? _cacheCartes;
    private DateTime _cacheDate;
    private Task<List<Carte>?>? _chargementEnCours;
    private static readonly TimeSpan DureeCache = TimeSpan.FromMinutes(10);

    #region Authentification

    public async Task<bool> LoginAsync(string username, string password)
    {
        return await SeConnecterAsync(username, password);
    }

 
    public async Task<bool> SeConnecterAsync(string username, string password)
    {
        var response = await _http.PostAsJsonAsync("auth/login", new { username, password });
        _username = username;

        if (!response.IsSuccessStatusCode)
            return false;

        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();

        if (!await SauverJetonsAsync(result))
            return false;

        if (result!.User == null)
            return false;

        Profil.Definir(new Profil(
            result.User.Id,
            result.User.DisplayName ?? result.User.Username,
            result.User.Balance,
            result.AccessToken));



        try { await ChargerCollectionAsync(); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Collection KO : " + ex.Message); }

        return true;

    }


    public async Task<Profil?> GetProfilAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(
        () => _http.GetAsync("auth/me")
    );

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        return null;
    }

    public async Task<string?> InscrireAsync(string username, string password)
    {
        var response = await _http.PostAsJsonAsync("auth/register", new { username, password });

        if (response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadAsStringAsync();
    }

    public async Task<bool> RefreshAsync()
    {
        var refreshToken = await SecureStorage.Default.GetAsync("refresh_token");
        if (string.IsNullOrEmpty(refreshToken)) return false;

        var response = await _http.PostAsJsonAsync("auth/refresh", new { refreshToken });
        if (!response.IsSuccessStatusCode) return false;

        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();
        return await SauverJetonsAsync(result);
    }


    

    public Task SeDeconnecterAsync()

    {
        _http.DefaultRequestHeaders.Authorization = null;
        SecureStorage.Default.Remove("token");
        SecureStorage.Default.Remove("refresh_token");
        return Task.CompletedTask;




    }

    private async Task<bool> SauverJetonsAsync(TokenResponse? result)
    {
        if (string.IsNullOrEmpty(result?.AccessToken))
            return false;

        await SecureStorage.Default.SetAsync("token", result.AccessToken);

        if (!string.IsNullOrEmpty(result.RefreshToken))
            await SecureStorage.Default.SetAsync("refresh_token", result.RefreshToken);

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", result.AccessToken);
        return true;
    }

    #endregion

    #region Appels protégés

    // Règle commune : 401 -> un seul refresh -> sinon déconnexion + exception.
    // Le ViewModel qui appelle attrape UnauthorizedAccessException et redirige.
    private async Task<HttpResponseMessage> EnvoyerAvecRenouvellementAsync(
        Func<Task<HttpResponseMessage>> envoyer)
    {
        var response = await envoyer();

        if (response.StatusCode != HttpStatusCode.Unauthorized)
            return response;

        // Une seule tentative de renouvellement, pas de boucle
        if (await RefreshAsync())
            response = await envoyer();

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {

            await ServiceApi.Instance.SeDeconnecterAsync();

            throw new UnauthorizedAccessException("Session expirée.");
        }

        return response;
    }

    public async Task<string> GetDonneesAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(() => _http.GetAsync("cards"));
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    // Récupère une liste de cartes depuis l'API
    public Task<List<Carte>?> GetCartesAsync(bool forcer = false)
    {
        if (!forcer && _cacheCartes != null && DateTime.UtcNow - _cacheDate < DureeCache)
            return Task.FromResult<List<Carte>?>(_cacheCartes);

        // si un chargement est déjà en cours, on le partage
        _chargementEnCours ??= ChargerEtMettreEnCacheAsync();
        return _chargementEnCours;
    }

    private async Task<List<Carte>?> ChargerEtMettreEnCacheAsync()
    {
        try
        {
            var cartes = await TelechargerCartesAsync();
            _cacheCartes = cartes;
            _cacheDate = DateTime.UtcNow;
            return cartes;
        }
        finally
        {
            _chargementEnCours = null;
        }
    }

    private async Task<List<Carte>> TelechargerCartesAsync()
    {
        const int taillePage = 100;
        const int parallele = 4;

        async Task<List<Carte>> Page(int numero)
        {
            var r = await EnvoyerAvecRenouvellementAsync(
                () => _http.GetAsync($"cards?page={numero}&pageSize={taillePage}"));

            if (!r.IsSuccessStatusCode)
            {
                if (numero == 1) r.EnsureSuccessStatusCode();
                return new();   // page au-delà de la fin
            }

            var rep = await r.Content.ReadFromJsonAsync<ReponseCartes>();
            return rep?.Items ?? new();
        }

        var toutes = new List<Carte>();

        var premiere = await Page(1);
        toutes.AddRange(premiere);

        int taille = premiere.Count;   // taille de page réellement appliquée par l'API
        if (taille == 0) return toutes;

        int prochaine = 2;
        bool fini = false;

        while (!fini && prochaine < 60)
        {
            var pages = await Task.WhenAll(
                Enumerable.Range(prochaine, parallele).Select(Page));

            foreach (var items in pages)
            {
                // page vide, ou l'API ignore "page" et renvoie la première : on s'arrête
                if (items.Count == 0 || toutes.Any(c => c.Id == items[0].Id))
                {
                    fini = true;
                    break;
                }

                toutes.AddRange(items);

                if (items.Count < taille)   // dernière page, incomplète
                {
                    fini = true;
                    break;
                }
            }

            prochaine += parallele;
        }

        return toutes;
    }

    public async Task<Carte> GetCartePlusChereAsync()
    {
        List<Carte> cartes = await GetCartesAsync();

        Carte cartePlusChere = null;

        foreach (Carte carte in cartes)
        {
            if (carte.Quote == null)
                continue;

            if (cartePlusChere == null ||
                carte.Quote.Prix > cartePlusChere.Quote.Prix)
            {
                cartePlusChere = carte;
            }
        }

        return cartePlusChere;
    }

    public async Task<string> GetPortfolioBrutAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.GetAsync("portfolio"));
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        System.Diagnostics.Debug.WriteLine("=== PORTFOLIO === " + json);
        return json;
    }
    public async Task<PortfolioResponse?> GetPortfolioAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.GetAsync("portfolio"));
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<PortfolioResponse>();
    }

    public async Task ChargerCollectionAsync()
    {
        var portfolio = await GetPortfolioAsync();
        if (portfolio == null || Profil.Actuel == null) return;
        Profil.Actuel.Argent = (int)portfolio.Balance;

        var catalogue = await GetCartesAsync() ?? new();

        Profil.Actuel.CollCartes.Clear();

        foreach (var position in portfolio.Positions)
        {
            if (position.State != "owned") continue;

            var modele = catalogue.FirstOrDefault(c => c.Id == position.Card.Id) ?? position.Card;

            // une copie par position, pour pouvoir porter l'id de position
            var carte = new Carte
            {
                Id = modele.Id,
                Nom = modele.Nom,
                Nationalite = modele.Nationalite,
                Style = modele.Style,
                Rarete = modele.Rarete,
                ImageUrl = modele.ImageUrl,
                Quote = modele.Quote,
                PositionId = position.Id
            };

            Profil.Actuel.CollCartes.Add(carte);

        }
    }

    // null = succès, sinon le message d'erreur renvoyé par l'API
    public async Task<string?> AcheterCarteAsync(string idCarte, int quantite = 1)
    {
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.PostAsJsonAsync("orders/buy", new { cardId = idCarte, quantity = quantite }));

        if (response.IsSuccessStatusCode)
            return null;

        var erreur = await response.Content.ReadAsStringAsync();
        return string.IsNullOrWhiteSpace(erreur) ? "Achat impossible." : erreur;
    }

    public async Task<string?> MettreEnVenteAsync(string copyId, decimal prix)
    {
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.PostAsJsonAsync("offers", new { copyId, price = prix }));

        if (response.IsSuccessStatusCode)
        {
            var corps = await response.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine("=== OFFRE CREEE === " + corps);
            return null;
        }

        var erreur = await response.Content.ReadAsStringAsync();
        System.Diagnostics.Debug.WriteLine($"POST /offers -> {(int)response.StatusCode} : {erreur}");
        return string.IsNullOrWhiteSpace(erreur)
            ? $"Mise en vente impossible ({(int)response.StatusCode})."
            : erreur;
    }

    public async Task<List<Annonce>> GetMesAnnoncesAsync()
    {
        var resultat = new List<Annonce>();
        var catalogue = await GetCartesAsync() ?? new();

        foreach (var carte in catalogue)
        {
            var r = await EnvoyerAvecRenouvellementAsync(
                () => _http.GetAsync($"cards/{carte.Id}/offers"));

            if (!r.IsSuccessStatusCode) continue;

            var reponse = await r.Content.ReadFromJsonAsync<OffresReponse>();
            if (reponse?.Items == null) continue;

            foreach (var o in reponse.Items)
            {
                System.Diagnostics.Debug.WriteLine($"Offre de '{o.Seller}' (moi : '{_username}' / '{Profil.Actuel?.Nom}')");

                bool estMoi = string.Equals(o.Seller, _username, StringComparison.OrdinalIgnoreCase)
                           || string.Equals(o.Seller, Profil.Actuel?.Nom, StringComparison.OrdinalIgnoreCase);

                if (o.Status == "active" && estMoi)
                {
                    resultat.Add(new Annonce
                    {
                        OffreId = o.Id,
                        Prix = o.Price,
                        Carte = carte
                    });
                }
            }
        }

        return resultat;
    }

    // null = succès, sinon le message d'erreur de l'API
    public async Task<string?> AnnulerAnnonceAsync(string offerId)
    {
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.DeleteAsync($"offers/{offerId}"));

        if (response.IsSuccessStatusCode)
            return null;

        var erreur = await response.Content.ReadAsStringAsync();
        System.Diagnostics.Debug.WriteLine($"DELETE /offers/{offerId} -> {(int)response.StatusCode} : {erreur}");
        return string.IsNullOrWhiteSpace(erreur)
            ? $"Annulation impossible ({(int)response.StatusCode})."
            : erreur;
    }

    #endregion
}