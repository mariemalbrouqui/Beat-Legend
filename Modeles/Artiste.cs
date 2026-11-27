using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Beat_Legend.Modeles
{
    public class Artiste
    {
        #region Attributs
        int id;
        string nom;
        string nationalite;
        string rarete;
        string style;
        #endregion

        #region Constructeurs
        public Artiste(int id, string nom, string nationalite, string rarete, string style)
        {
            this.id = id;
            this.nom = nom;
            this.nationalite = nationalite;
            this.rarete = rarete;
            this.style = style;
        }
        #endregion

        #region Getters/Setters

        [JsonPropertyName("id")]
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        [JsonPropertyName("name")]
        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }

        [JsonPropertyName("nationality")]
        public string Nationalite
        {
            get { return nationalite; }
            set { nationalite = value; }
        }

        [JsonPropertyName("rarity")]
        public string Rarete
        {
            get { return rarete; }
            set { rarete = value; }
        }

        [JsonPropertyName("style")]
        public string Style
        {
            get { return style; }
            set { style = value; }
        }
        #endregion

        #region Méthodes
        #endregion
    }
}
