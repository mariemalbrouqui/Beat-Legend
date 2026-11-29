using Beat_Legend.Modeles;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Beat_Legend.Services;

public sealed class ServiceApi
{
    public static ServiceApi Instance { get; } = new();

    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api-cartes-g1.fldsio.com/")
    };

    private string? _refreshToken;

    public async Task<bool> LoginAsync(string username, string password)
    {
        return await SeConnecterAsync(username, password);
    }

    public async Task<bool> SeConnecterAsync(string username, string password)
    {
        var response = await _http.PostAsJsonAsync("auth/login", new { username, password });
        if (!response.IsSuccessStatusCode) return false;

        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();
        return SauverJetons(result);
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
        if (string.IsNullOrEmpty(_refreshToken)) return false;

        var response = await _http.PostAsJsonAsync("auth/refresh", new { refreshToken = _refreshToken });
        if (!response.IsSuccessStatusCode) return false;

        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();
        return SauverJetons(result);
    }

    // Exemple d'appel protégé : le jeton est envoyé automatiquement
    public async Task<string> GetDonneesAsync()
    {
        var response = await _http.GetAsync("cards");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    //Récupère une liste de carte depuis l'API
    public async Task<List<Carte>?> GetCartesAsync()
    {
        var reponse = await _http.GetFromJsonAsync<ReponseCartes>("cards");
        return reponse?.Items;
    }

    private bool SauverJetons(TokenResponse? result)
    {
        if (string.IsNullOrEmpty(result?.Token))
        {
            return false;
        }

        _refreshToken = result.RefreshToken ?? _refreshToken;
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", result.Token);
        return true;
    }
}

public record TokenResponse(string Token, string? RefreshToken);
