using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Beat_Legend.Modeles
{
    public class Carte
    {
        #region Attributs
        int id;
        Artiste artiste;
        Statut statut;
        string rarete;
        string imageUrl;
        int prix;
        #endregion

        #region Constructeurs
        public Carte(int id, Artiste artiste, Statut statut, string rarete, string imageUrl, int prix)
        {
            this.id = id;
            this.artiste = artiste;
            this.statut = statut;
            this.rarete = rarete;
            this.imageUrl = imageUrl;
            this.prix = prix;
        }
        #endregion

        #region Getters/Setters
        [JsonPropertyName("id")]
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public Artiste Artiste
        {
            get { return artiste; }
            set { artiste = value; }
        }

        public Statut Statut
        {
            get { return statut; }
            set { statut = value; }
        }

        [JsonPropertyName("rarity")]
        public string Rarete
        {
            get { return rarete; }
            set { rarete = value; }
        }

        [JsonPropertyName("imageUrl")]
        public string ImageUrl
        {
            get { return imageUrl; }
            set { imageUrl = value; }
        }
        
        [JsonPropertyName("price")]
        public int Prix
        {
            get { return prix; }
            set { prix = value; }
        }
        #endregion

        #region Méthodes
        #endregion
    }
}
