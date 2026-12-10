using System;
using System.Collections.Generic;
using System.Text;

namespace Beat_Legend.Core.Modeles
{
    public class Booster
    {
        #region Attributs
        int id;
        List<Carte> collCartes = new();
        #endregion

        #region Constructeurs
        public Booster(int id)
        {
            this.id = id;
        }
        #endregion

        #region Getters/Setters
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public List<Carte> CollCartes
        {
            get { return collCartes; }
            set { collCartes = value; }
        }
        #endregion

        #region Méthodes
        #endregion


    }
}
