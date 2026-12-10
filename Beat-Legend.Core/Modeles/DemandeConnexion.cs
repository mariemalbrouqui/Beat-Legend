using Newtonsoft.Json;

namespace Beat_Legend.Core.Modeles
{
    internal class DemandeConnexion
    {
        [JsonProperty("username")] // jsonProperty indique le nom du champ dans le JSON (l'API attend "username" et "password")
        public string Username { get; set; } = string.Empty;

        [JsonProperty("password")]
        public string Password { get; set; } = string.Empty;
    }
}
