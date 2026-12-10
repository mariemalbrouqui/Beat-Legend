using System;
using System.Collections.Generic;
using System.Text;

namespace Beat_Legend.Core.Modeles
{
    public class Annonce
    {
        #region Attributs
        string offreId = "";
        decimal prix;
        Carte carte = new();
        #endregion

        #region Constructeurs
        public Annonce()
        {
        }

        public Annonce(string offreId, decimal prix, Carte carte)
        {
            this.offreId = offreId;
            this.prix = prix;
            this.carte = carte;
        }
        #endregion

        #region Getters/Setters
        public string OffreId { get => offreId; set => offreId = value; }
        public decimal Prix { get => prix; set => prix = value; }
        public Carte Carte { get => carte; set => carte = value; }
        #endregion
    }
}
