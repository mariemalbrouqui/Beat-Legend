using Beat_Legend.Modeles;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Beat_Legend.Services;

public record TokenResponse(string Token, string? RefreshToken);
public sealed class ServiceApi
{
    public static ServiceApi Instance { get; } = new();

    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api-cartes-g1.fldsio.com/")
    };

    

    public async Task<bool> LoginAsync(string username, string password)
    {
        return await SeConnecterAsync(username, password);
    }

    public async Task<bool> SeConnecterAsync(string username, string password)
    {
        var response = await _http.PostAsJsonAsync("auth/login", new { username, password });
        if (!response.IsSuccessStatusCode) return false;

        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();
        return await SauverJetonsAsync(result);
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

    // Exemple d'appel protégé : le jeton est envoyé automatiquement

    public async Task<string> GetDonneesAsync()
    {
        var response = await _http.GetAsync("cards");

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            // Une seule tentative de renouvellement, pas de boucle
            if (await RefreshAsync())
                response = await _http.GetAsync("cards");

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await SeDeconnecterAsync();
                throw new UnauthorizedAccessException("Session expirée.");
            }
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    private async Task<bool> SauverJetonsAsync(TokenResponse? result)


    //Récupère une liste de carte depuis l'API
    public async Task<List<Carte>?> GetCartesAsync()
    {
        var reponse = await _http.GetFromJsonAsync<ReponseCartes>("cards");
        return reponse?.Items;
    }

    private bool SauverJetons(TokenResponse? result)

    {
        if (string.IsNullOrEmpty(result?.Token))
            return false;

        await SecureStorage.Default.SetAsync("token", result.Token);

        if (!string.IsNullOrEmpty(result.RefreshToken))
            await SecureStorage.Default.SetAsync("refresh_token", result.RefreshToken);

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", result.Token);
        return true;
    }


    public async Task SeDeconnecterAsync()
    {
        _http.DefaultRequestHeaders.Authorization = null;
        SecureStorage.Default.Remove("token");
        SecureStorage.Default.Remove("refresh_token");
        return Task.CompletedTask;


    }
}

  


