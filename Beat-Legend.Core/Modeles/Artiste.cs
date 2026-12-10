
using System.Text.Json.Serialization;

namespace Beat_Legend.Core.Modeles;

public class Artiste
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("name")]
    public string Nom { get; set; } = "";

    [JsonPropertyName("nationality")]
    public string Nationalite { get; set; } = "";

    [JsonPropertyName("flag")]
    public string Drapeau { get; set; } = "";

    [JsonPropertyName("style")]
    public string Style { get; set; } = "";

    [JsonPropertyName("imageUrl")]
    public string Image { get; set; } = "";

    // La valeur doit correspondre à l'Id dans raretes.json
    [JsonPropertyName("rarity")]
    public string RareteId { get; set; } = "";

    [JsonPropertyName("quote")]
    public Cotation? Quote { get; set; }
}

public class Cotation
{
    [JsonPropertyName("price")]
    public decimal Prix { get; set; }

    [JsonPropertyName("change")]
    public decimal Variation { get; set; }

    [JsonPropertyName("currency")]
    public string Devise { get; set; } = "";

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("version")]
    public int Version { get; set; }
}
