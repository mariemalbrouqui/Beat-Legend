using Newtonsoft.Json;

namespace Beat_Legend.Modeles
{
    internal class DemandeConnexion
    {
        [JsonProperty("username")]
        public string Username { get; set; } = string.Empty;

        [JsonProperty("password")]
        public string Password { get; set; } = string.Empty;
    }
}
