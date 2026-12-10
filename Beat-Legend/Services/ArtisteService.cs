using System.Text.Json;
using System.Text.Json.Serialization;
using Beat_Legend.Modeles;
using Beat_Legend.Core.Modeles;
using Microsoft.Maui.Storage;

namespace Beat_Legend.Services;

public class ArtisteService
{
    private const string ApiUrl =
        "https://api-cartes-g1.fldsio.com/";

    private const int PageSize = 20;

    private static readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri(ApiUrl),
        Timeout = TimeSpan.FromSeconds(30)
    };

    private readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<List<Artiste>> ChargerArtistesAsync()
    {
        var tousLesArtistes = new List<Artiste>();
        int page = 1;

        while (true)
        {
            string url = $"cards?page={page}&pageSize={PageSize}";
            using var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            await using var stream =
                await response.Content.ReadAsStreamAsync();

            var resultat =
                await JsonSerializer.DeserializeAsync<CardsResponse>(
                    stream, _options);

            var artistes = resultat?.Items ?? new List<Artiste>();
            if (artistes.Count == 0)
            {
                break;
            }

            tousLesArtistes.AddRange(artistes);
            if (artistes.Count < PageSize)
            {
                break;
            }

            page++;
        }

        return tousLesArtistes;
    }

    public async Task<List<Rarete>> ChargerRaretesAsync()
    {
        using var stream =
            await FileSystem.OpenAppPackageFileAsync("raretes.json");

        return await JsonSerializer.DeserializeAsync<List<Rarete>>(
            stream, _options) ?? new List<Rarete>();
    }

    private class CardsResponse
    {
        [JsonPropertyName("items")]
        public List<Artiste> Items { get; set; } = new();
    }
}
