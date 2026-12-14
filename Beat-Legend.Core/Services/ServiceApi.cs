// ===================== IMPORTATIONS (using) =====================

using Beat_Legend.Core.Modeles;          // Nos classes de données (Carte, Profil, Annonce, ReponseCartes...)
using Beat_Legend.Core.Services;         // IStockageJetons
using System.Net;                        // Pour HttpStatusCode (par exemple 401 Unauthorized)
using System.Net.Http.Headers;           // Pour ajouter le jeton (JWT) dans les requêtes
using System.Net.Http.Json;              // Pour envoyer / lire du JSON facilement
using System.Text.Json;

namespace Beat_Legend.Services;

// ===================== DTO (objets de transfert de données) =====================

// Informations du joueur connecté
public record UserDto(Guid Id, string Username, string? DisplayName, decimal Balance);

// Réponse de l'API à la connexion (auth/login) ou au renouvellement (auth/refresh)
public record TokenResponse(string AccessToken, string? RefreshToken, int ExpiresIn, UserDto? User);

// Une carte possédée par le joueur dans son portefeuille
public record PositionDto(
    string Id,
    string State,
    decimal AcquisitionCost,
    Carte Card,
    decimal CurrentValue,
    decimal Performance);

// Réponse de la route portfolio
public record PortfolioResponse(
    decimal Balance,
    string? Currency,
    List<PositionDto> Positions,
    decimal AcquisitionCost,
    decimal CurrentValue,
    decimal Performance);

// Une offre de vente sur le marché
public record OffreDto(string Id, decimal Price, string Status, string CopyId, string CardId, string Seller);

// Réponse de la route cards/{id}/offers
public record OffresReponse(string CardId, List<OffreDto> Items);

public record RecuAchat(string? Id, string? Status);

// Les réponses de réservation, d'ordre conditionnel et de transaction ne sont
// pas décrites dans le fichier OpenAPI : JsonElement permet de conserver leur JSON.
public record ResultatReservation(JsonElement? Donnees, string? Erreur)
{
    public bool Succes => Erreur == null;
}

// ===================== LE SERVICE =====================
// Implémente IServiceApi (comme ShellNavigationService implémente INavigationService).
public sealed class ServiceApi : IServiceApi
{
    // ===================== SINGLETON =====================
    public static ServiceApi? Instance { get; set; }

    private readonly IStockageJetons _stockage;
    private readonly IServiceNotificationsApi? _notification;
    private readonly SemaphoreSlim _verrou = new(1, 1);

    // Objet qui envoie les requêtes HTTP à l'API.
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api-cartes-g1.fldsio.com/")
    };

    // Identifiant saisi à la connexion (sert à reconnaître nos annonces)
    private string _username = "";

    // --- Cache des cartes ---
    private List<Carte>? _cacheCartes;
    private DateTime _cacheDate;
    private Task<List<Carte>?>? _chargementEnCours;
    private bool _cacheEstPerime;
    private static readonly TimeSpan DureeCache = TimeSpan.FromMinutes(10);

    public bool CartesPerimees =>
        _cacheCartes != null && (_cacheEstPerime || DateTime.UtcNow - _cacheDate >= DureeCache);

    public DateTime? DerniereMajCartesUtc =>
        _cacheCartes == null ? null : _cacheDate;

    // ===================== CONSTRUCTEUR =====================
    // http et stockage sont facultatifs : pratique pour les tests.
    // Sans stockage fourni, on utilise StockageJetonsSecurise (comme le reste de l'app).
    public ServiceApi(HttpClient? http = null, IStockageJetons? stockage = null, IServiceNotificationsApi? notifications = null)
    {
        if (http != null)
            _http = http;

        _stockage = stockage
            ?? throw new ArgumentNullException(nameof(stockage));

        _notification = notifications;
    }

    #region Authentification

    // Connexion (nom court). Elle appelle simplement SeConnecterAsync.
    public Task<bool> LoginAsync(string username, string password)
        => SeConnecterAsync(username, password);

    // Connexion du joueur. Renvoie true si ça a marché, false sinon.
    public async Task<bool> SeConnecterAsync(string username, string password)
    {
        // 1. Envoyer l'identifiant et le mot de passe à l'API (POST auth/login).
        var response = await _http.PostAsJsonAsync("auth/login", new { username, password });

        // 2. Mémoriser l'identifiant saisi
        _username = username;

        // 3. Si l'API refuse, on s'arrête.
        if (!response.IsSuccessStatusCode)
            return false;

        // 4. Transformer le JSON reçu en objet TokenResponse
        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();

        // 5. Enregistrer les jetons (via IStockageJetons et dans le HttpClient)
        if (!await SauverJetonsAsync(result))
            return false;

        // 6. Sans infos du joueur, on ne peut pas continuer
        if (result!.User == null)
            return false;

        // 7. Créer le profil du joueur connecté
        Profil.Definir(new Profil(
            result.User.Id,
            result.User.DisplayName ?? result.User.Username,
            result.User.Balance,
            result.AccessToken));

        // 8. Charger les cartes du joueur. Une erreur n'empêche pas la connexion.
        try { await ChargerCollectionAsync(); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Collection KO : " + ex.Message); }

        // 9. Démarrer les notifications.
        try
        {
            if (_notification != null)
            {
                await _notification.DemarrerNotificationsAsync();
            }
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Notifications KO : " + ex.Message); }

        return true;
    }

    // Création d'un compte. Renvoie null si tout s'est bien passé.
    public async Task<string?> InscrireAsync(string username, string password, string displayName)
    {
        var response = await _http.PostAsJsonAsync("auth/register", new { username, password, displayName });

        if (response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadAsStringAsync();
    }

    // Demande un nouveau jeton d'accès grâce au jeton de renouvellement.
    public async Task<bool> RefreshAsync()
    {
        // 1. Lire le jeton de renouvellement via IStockageJetons (et non SecureStorage en direct,
        //    pour que les tests puissent remplacer le stockage par StockageJetonsFaux).
        var refreshToken = await _stockage.LireAsync("refresh_token");
        if (string.IsNullOrEmpty(refreshToken)) return false;

        // 2. Le présenter à l'API (POST auth/refresh)
        var response = await _http.PostAsJsonAsync("auth/refresh", new { refreshToken });
        if (!response.IsSuccessStatusCode) return false;

        // 3. Enregistrer les nouveaux jetons
        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();
        return await SauverJetonsAsync(result);
    }

    // Déconnexion : on oublie les jetons.
    public async Task SeDeconnecterAsync()
    {
        // Retirer le jeton des requêtes suivantes
        _http.DefaultRequestHeaders.Authorization = null;

        // Supprimer les jetons enregistrés (via IStockageJetons)
        await _stockage.SupprimerAsync("token");
        await _stockage.SupprimerAsync("refresh_token");

        // Arrêter les notifications
        if (_notification != null)
        {
            _notification?.ArreterNotificationsAsync();
        }
        _username = "";
        Profil.Vider();
    }

    // Enregistre les jetons reçus. Renvoie false s'il n'y a pas de jeton d'accès.
    private async Task<bool> SauverJetonsAsync(TokenResponse? result)
    {
        if (string.IsNullOrEmpty(result?.AccessToken))
            return false;

        await _stockage.SauverAsync("token", result.AccessToken);

        if (!string.IsNullOrEmpty(result.RefreshToken))
            await _stockage.SauverAsync("refresh_token", result.RefreshToken);

        // Ajouter le jeton à TOUTES les prochaines requêtes du HttpClient
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", result.AccessToken);
        return true;
    }

    #endregion

    #region Appels protégés

    // Utilisée pour TOUS les appels qui exigent un joueur connecté.
    // Si l'API répond 401 -> un seul renouvellement -> on renvoie la requête
    // -> si ça échoue encore : déconnexion + exception.
    private async Task<HttpResponseMessage> EnvoyerAvecRenouvellementAsync(
    Func<Task<HttpResponseMessage>> envoyer)
    {
        // Sauvegarde le jeton actuellement utilisé avant l'envoi de la requête
        var jetonAvant = _http.DefaultRequestHeaders.Authorization?.Parameter;

        // Exécute la requête HTTP passée en paramètre
        var response = await envoyer();

        // Si la réponse n'est pas "401 Unauthorized",
        // le jeton est valide et on retourne directement la réponse
        if (response.StatusCode != HttpStatusCode.Unauthorized)
            return response;

        bool ok;

        // Empêche plusieurs requêtes de renouveler le jeton en même temps
        await _verrou.WaitAsync();
        try
        {
            // Vérifie si une autre requête a déjà renouvelé le jeton
            // Si le jeton a changé, inutile de refaire un RefreshAsync()
            // Sinon, tente de renouveler le jeton
            ok = _http.DefaultRequestHeaders.Authorization?.Parameter != jetonAvant
                 || await RefreshAsync();
        }
        finally
        {
            // Libère le verrou pour permettre aux autres requêtes de continuer
            _verrou.Release();
        }

        // Si le renouvellement a réussi,
        // on réessaie la requête avec le nouveau jeton
        if (ok)
            response = await envoyer();

        // Si même après le renouvellement la réponse est toujours 401,
        // l'utilisateur doit être déconnecté
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await SeDeconnecterAsync();

            throw new UnauthorizedAccessException(
                "Session expirée.");
        }

        // Retourne la réponse finale
        return response;
    }

    // Récupère le JSON brut de la route cards (utile pour tester)
    public async Task<string> GetDonneesAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(() => _http.GetAsync("cards"));
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    // Récupère la liste des cartes depuis l'API. forcer = true : on ignore le cache.
    public Task<List<Carte>?> GetCartesAsync(bool forcer = false)
    {
        if (!forcer && _cacheCartes != null && DateTime.UtcNow - _cacheDate < DureeCache)
        {
            _cacheEstPerime = false;
            return Task.FromResult<List<Carte>?>(_cacheCartes);
        }

        if (_cacheCartes != null)
            _cacheEstPerime = true;

        _chargementEnCours ??= ChargerEtMettreEnCacheAsync();
        return _chargementEnCours;
    }

    // Télécharge les cartes puis les garde dans le cache.
    private async Task<List<Carte>?> ChargerEtMettreEnCacheAsync()
    {
        try
        {
            var cartes = await TelechargerCartesAsync();
            _cacheCartes = cartes;
            _cacheDate = DateTime.UtcNow;
            _cacheEstPerime = false;
            return cartes;
        }
        catch (Exception ex) when (_cacheCartes != null &&
            (ex is HttpRequestException || ex is TaskCanceledException))
        {
            System.Diagnostics.Debug.WriteLine(
                "Actualisation du catalogue impossible, utilisation du cache périmé : " + ex.Message);
            _cacheEstPerime = true;
            return _cacheCartes;
        }
        finally
        {
            _chargementEnCours = null;
        }
    }

    // Télécharge TOUTES les cartes, par pages de 100, 4 pages à la fois.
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
                return new();
            }

            var rep = await r.Content.ReadFromJsonAsync<ReponseCartes>();
            return rep?.Items ?? new();
        }

        var toutes = new List<Carte>();

        var premiere = await Page(1);
        toutes.AddRange(premiere);

        int taille = premiere.Count;
        if (taille == 0) return toutes;

        int prochaine = 2;
        bool fini = false;

        while (!fini && prochaine < 60)
        {
            var pages = await Task.WhenAll(
                Enumerable.Range(prochaine, parallele).Select(Page));

            foreach (var items in pages)
            {
                if (items.Count == 0 || toutes.Any(c => c.Id == items[0].Id))
                {
                    fini = true;
                    break;
                }

                toutes.AddRange(items);

                if (items.Count < taille)
                {
                    fini = true;
                    break;
                }
            }

            prochaine += parallele;
        }

        return toutes;
    }

    // Renvoie la carte qui a le prix le plus élevé
    public async Task<Carte?> GetCartePlusChereAsync()
    {
        List<Carte> cartes = await GetCartesAsync() ?? new();

        Carte? cartePlusChere = null;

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

    // Récupère le portefeuille en JSON brut (utile pour déboguer)
    public async Task<string> GetPortfolioBrutAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.GetAsync("portfolio"));
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        System.Diagnostics.Debug.WriteLine("=== PORTFOLIO === " + json);
        return json;
    }

    // Récupère le portefeuille sous forme d'objet PortfolioResponse
    public async Task<PortfolioResponse?> GetPortfolioAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.GetAsync("portfolio"));
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<PortfolioResponse>();
    }

    // Remplit la collection de cartes du joueur connecté (Profil.Actuel.CollCartes)
    public async Task ChargerCollectionAsync()
    {
        var portfolio = await GetPortfolioAsync();

        if (portfolio == null || Profil.Actuel == null) return;

        Profil.Actuel.Argent = portfolio.Balance;

        var catalogue = await GetCartesAsync() ?? new();

        Profil.Actuel.CollCartes.Clear();

        foreach (var position in portfolio.Positions)
        {
            if (position.State != "owned") continue;

            var modele = catalogue.FirstOrDefault(c => c.Id == position.Card.Id) ?? position.Card;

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

    // Offres actives d'une carte (sans les miennes), de la moins chère à la plus chère
    public async Task<List<OffreDto>> GetOffresAsync(string cardId)
    {
        var r = await EnvoyerAvecRenouvellementAsync(
            () => _http.GetAsync($"cards/{cardId}/offers"));
        r.EnsureSuccessStatusCode();

        var reponse = await r.Content.ReadFromJsonAsync<OffresReponse>();

        return reponse?.Items?
            .Where(o => o.Status == "active"
                && !string.Equals(o.Seller, _username, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(o.Seller, Profil.Actuel?.Nom, StringComparison.OrdinalIgnoreCase))
            .OrderBy(o => o.Price)
            .ToList() ?? new();
    }

    // Achète une carte. null = succès, sinon message d'erreur.
    public async Task<string?> AcheterOffreAsync(string offerId)
    {
        // Même joueur + même offre = même clé tant que le résultat est incertain
        var nom = $"achat_{_username}_{offerId}";
        var cle = await _stockage.LireAsync(nom);
        if (string.IsNullOrEmpty(cle))
        {
            cle = Guid.NewGuid().ToString();
            await _stockage.SauverAsync(nom, cle);
        }

        try
        {
            var response = await EnvoyerAvecRenouvellementAsync(() =>
            {
                var requete = new HttpRequestMessage(HttpMethod.Post, "orders/buy")
                {
                    Content = JsonContent.Create(new { offerId })
                };
                requete.Headers.Add("Idempotency-Key", cle);
                return _http.SendAsync(requete);
            });

            var code = (int)response.StatusCode;
            var corps = await response.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine($"=== RECU === {code} : {corps}");

            if (!response.IsSuccessStatusCode)
            {
                bool incertain = code >= 500 || code is 408 or 409 or 425 or 429;
                if (!incertain) await _stockage.SupprimerAsync(nom);
                return string.IsNullOrWhiteSpace(corps) ? $"Achat impossible ({code})." : corps;
            }

            if (!RecuValide(corps))
                return "Achat non confirmé. Vérifiez votre collection ou réessayez.";

            await _stockage.SupprimerAsync(nom);
            return null;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return "Connexion interrompue. Vérifiez votre collection avant de réessayer.";
        }
    }

    // Met une carte en vente à un prix donné. null = succès.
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

    // Récupère les annonces (offres de vente) du joueur connecté.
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

    // Annule une annonce. null = succès.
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

    // Réserve une offre pendant un nombre de minutes donné (5 minutes par défaut).
    public async Task<ResultatReservation> ReserverOffreAsync(
        string offerId, int durationMinutes = 5)
    {
        if (string.IsNullOrWhiteSpace(offerId))
            return new ResultatReservation(null, "Identifiant d'offre manquant.");

        if (durationMinutes <= 0)
            return new ResultatReservation(null, "La durée de réservation doit être positive.");

        var response = await EnvoyerAvecRenouvellementAsync(() =>
            _http.PostAsJsonAsync(
                $"offers/{offerId}/reservations",
                new { durationMinutes }));

        var corps = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            return new ResultatReservation(null, ErreurApi(response, corps, "Réservation impossible"));

        return new ResultatReservation(AnalyserJsonOptionnel(corps), null);
    }

    // Annule une réservation existante : DELETE /reservations/{id}.
    public async Task<string?> AnnulerReservationAsync(string reservationId)
    {
        if (string.IsNullOrWhiteSpace(reservationId))
            return "Identifiant de réservation manquant.";

        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.DeleteAsync($"reservations/{reservationId}"));

        if (response.IsSuccessStatusCode)
            return null;

        var corps = await response.Content.ReadAsStringAsync();
        return ErreurApi(response, corps, "Annulation de réservation impossible");
    }

    // Liste les ordres conditionnels enregistrés côté serveur.
    public async Task<JsonElement?> GetOrdresConditionnelsAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.GetAsync("conditional-orders"));
        response.EnsureSuccessStatusCode();

        var corps = await response.Content.ReadAsStringAsync();
        return AnalyserJsonOptionnel(corps);
    }

    // Crée un ordre conditionnel côté serveur.
    public async Task<ResultatReservation> CreerOrdreConditionnelAsync(
        string type,
        string cardId,
        string? copyId,
        decimal threshold,
        int quantity = 1,
        DateTimeOffset? expiresAt = null)
    {
        if (string.IsNullOrWhiteSpace(type))
            return new ResultatReservation(null, "Type d'ordre manquant.");
        if (string.IsNullOrWhiteSpace(cardId))
            return new ResultatReservation(null, "Identifiant de carte manquant.");
        if (threshold <= 0)
            return new ResultatReservation(null, "Le seuil doit être supérieur à zéro.");
        if (quantity <= 0)
            return new ResultatReservation(null, "La quantité doit être supérieure à zéro.");

        var corpsDemande = new { type, cardId, copyId, threshold, quantity, expiresAt };

        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.PostAsJsonAsync("conditional-orders", corpsDemande));

        var corps = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            return new ResultatReservation(null, ErreurApi(response, corps, "Création de l'ordre impossible"));

        return new ResultatReservation(AnalyserJsonOptionnel(corps), null);
    }

    // Modifie le seuil et/ou l'expiration d'un ordre existant.
    public async Task<string?> ModifierOrdreConditionnelAsync(
        string orderId,
        decimal? threshold,
        DateTimeOffset? expiresAt)
    {
        if (string.IsNullOrWhiteSpace(orderId))
            return "Identifiant d'ordre manquant.";

        var response = await EnvoyerAvecRenouvellementAsync(() =>
            _http.PatchAsJsonAsync(
                $"conditional-orders/{orderId}",
                new { threshold, expiresAt }));

        if (response.IsSuccessStatusCode)
            return null;

        var corps = await response.Content.ReadAsStringAsync();
        return ErreurApi(response, corps, "Modification de l'ordre impossible");
    }

    // Supprime un ordre conditionnel : DELETE /conditional-orders/{id}.
    public async Task<string?> SupprimerOrdreConditionnelAsync(string orderId)
    {
        if (string.IsNullOrWhiteSpace(orderId))
            return "Identifiant d'ordre manquant.";

        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.DeleteAsync($"conditional-orders/{orderId}"));

        if (response.IsSuccessStatusCode)
            return null;

        var corps = await response.Content.ReadAsStringAsync();
        return ErreurApi(response, corps, "Suppression de l'ordre impossible");
    }

    // Historique d'activité financière : GET /transactions?page=...&pageSize=...
    public async Task<JsonElement?> GetTransactionsAsync(int page = 1, int pageSize = 20)
    {
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page));
        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.GetAsync($"transactions?page={page}&pageSize={pageSize}"));
        response.EnsureSuccessStatusCode();

        var corps = await response.Content.ReadAsStringAsync();
        return AnalyserJsonOptionnel(corps);
    }

    // Offre une carte à un autre joueur. null = succès.
    public async Task<string?> OffrirCarteAsync(string copyId, string destinataire)
    {
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.PostAsJsonAsync("gifts", new { copyId, recipientUsername = destinataire }));

        if (response.IsSuccessStatusCode)
        {
            try
            {
                await ChargerCollectionAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Don effectué, mais portefeuille non actualisé : " + ex.Message);
            }

            return null;
        }

        var erreur = await response.Content.ReadAsStringAsync();
        System.Diagnostics.Debug.WriteLine($"POST /gifts -> {(int)response.StatusCode} : {erreur}");

        return string.IsNullOrWhiteSpace(erreur)
            ? $"Envoi impossible ({(int)response.StatusCode})."
            : erreur;
    }

    // ===================== OUTILS PRIVÉS =====================

    private static JsonElement? AnalyserJsonOptionnel(string corps)
    {
        if (string.IsNullOrWhiteSpace(corps))
            return null;

        using var document = JsonDocument.Parse(corps);
        return document.RootElement.Clone();
    }

    private static string ErreurApi(
        HttpResponseMessage response, string corps, string operation)
    {
        return string.IsNullOrWhiteSpace(corps)
            ? $"{operation} ({(int)response.StatusCode})."
            : corps;
    }

    private static bool RecuValide(string corps)
    {
        try
        {
            var recu = JsonSerializer.Deserialize<RecuAchat>(
                corps, new JsonSerializerOptions(JsonSerializerDefaults.Web));

            return recu is not null
                && !string.IsNullOrWhiteSpace(recu.Id)
                && string.Equals(recu.Status, "succeeded",
                    StringComparison.OrdinalIgnoreCase);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    #endregion
}