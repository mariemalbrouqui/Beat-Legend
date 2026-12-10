using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Beat_Legend.Core.Modeles
{
    public class Quote
    {
        #region Attributs
        decimal prix;
        decimal change;
        string currency;
        #endregion

        #region Constructeurs
        public Quote(decimal prix, decimal change, string currency)
        {
            this.prix = prix;
            this.change = change;
            this.currency = currency;
        }
        #endregion

        #region Getters/Setters

        [JsonPropertyName("price")]
        public decimal Prix
        {
            get { return prix; }
            set { prix = value; }
        }

        [JsonPropertyName("change")]
        public decimal Change
        {
            get { return change; }
            set { change = value; }
        }

        [JsonPropertyName("currency")]
        public string Currency
        {
            get { return currency; }
            set { currency = value; }
        }
        #endregion

        #region Méthodes
    
        #endregion
    }
}
