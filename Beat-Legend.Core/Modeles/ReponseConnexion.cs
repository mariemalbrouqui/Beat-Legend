using Newtonsoft.Json;

namespace Beat_Legend.Core.Modeles;

internal class ReponseConnexion
{
    [JsonProperty("token")] // jsonProperty indique le nom du champ dans le JSON (l'API renvoie "token")
    public string JetonAccess { get; set; } = string.Empty;
}