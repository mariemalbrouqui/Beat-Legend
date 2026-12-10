using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
namespace Beat_Legend.Core.Modeles
{
    internal class ErreurApi
    {
        #region Attribut
        private string message = "Erreur";// message par défaut si l'API ne renvoie rien
        #endregion
        #region Constructeur
        #endregion
        #region Getter/Setter
        [JsonProperty("message")] // jsonProperty indique le nom du champ dans le JSON (l'API renvoie "message")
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
