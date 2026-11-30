using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Beat_Legend.Modeles
{
    public class Carte
    {
        #region Attributs
        string id;
        Statut statut;
        string rarete;
        string imageUrl;
        Quote quote;


        #endregion

        #region Constructeurs
        public Carte()
        {
        }

        public Carte(string id, string rarete, string imageUrl, Quote quote)
        {
            this.id = id;
            this.rarete = rarete;
            this.imageUrl = imageUrl;
            this.quote = quote;
        }
        #endregion

        #region Getters/Setters
        [JsonPropertyName("id")]
        public string Id
        {
            get { return id; }
            set { id = value; }
        }

        [JsonPropertyName("name")]
        public string Nom { get; set; }

        [JsonPropertyName("nationality")]
        public string Nationalite { get; set; }

        [JsonPropertyName("style")]
        public string Style { get; set; }

        [JsonPropertyName("rarity")]
        public string Rarete { get; set; }

        [JsonPropertyName("imageUrl")]
        public string ImageUrl { get; set; }


        public Statut Statut
        {
            get { return statut; }
            set { statut = value; }
        }
        
        [JsonPropertyName("quote")]
        public Quote Quote
        {
            get { return quote; }
            set { quote = value; }
        }


        #endregion

        #region Méthodes
        #endregion
    }
}
