using Newtonsoft.Json;

namespace Beat_Legend.Modeles;

internal class ReponseConnexion
{
    [JsonProperty("token")]
    public string JetonAccess { get; set; } = string.Empty;
}