using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
namespace Beat_Legend.Modeles
{
    internal class ErreurApi
    {
        #region Attribut
        private string message = "Erreur";
        #endregion
        #region Constructeur
        #endregion
        #region Getter/Setter
        [JsonProperty("message")]
        public string Message
        {
            get { return message;}
            set { message = value; }
        }
        #endregion
        #region Methode
        #endregion
    }
}
