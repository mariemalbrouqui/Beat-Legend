using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Beat_Legend.Core.Modeles
{
    public class ReponseCartes
    {

        [JsonPropertyName("items")]
        public List<Carte> Items { get; set; } = new();

    }
}
