using Beat_Legend.Modeles;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Beat_Legend.Services;

public record UserDto(Guid Id, string Username, string? DisplayName, int Balance);
public record TokenResponse(string AccessToken,
    string? RefreshToken,
    int ExpiresIn,
    UserDto? User);

public sealed class ServiceApi
{
    public static ServiceApi Instance { get; } = new();

    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api-cartes-g1.fldsio.com/")
    };

    #region Authentification

    public async Task<bool> LoginAsync(string username, string password)
    {
        return await SeConnecterAsync(username, password);
    }

 
    public async Task<bool> SeConnecterAsync(string username, string password)
    {
        var response = await _http.PostAsJsonAsync("auth/login", new { username, password });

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

        return true;

    }


    public async Task<Profil?> GetProfilAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(
        () => _http.GetAsync("auth/me")
    );

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        System.Diagnostics.Debug.WriteLine("=== JSON ===");
        System.Diagnostics.Debug.WriteLine(json);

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


    public  Task SeDeconnecterAsync()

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

            ServiceApi.Instance.SeDeconnecterAsync();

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
    public async Task<List<Carte>?> GetCartesAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(() => _http.GetAsync("cards"));
        response.EnsureSuccessStatusCode();

        var reponse = await response.Content.ReadFromJsonAsync<ReponseCartes>();
        return reponse?.Items;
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

    #endregion
}