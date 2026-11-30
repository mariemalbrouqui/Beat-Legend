using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using Beat_Legend.Modeles;

namespace Beat_Legend.VuesModeles
{
    public partial class ProfilVuesModeles : ObservableObject
    {
        #region Attributs
        [ObservableProperty]
        private decimal valeurTotale;

        
        #endregion

        #region Constructeurs
            public ProfilVuesModeles()
                    {
                    }
        #endregion
        #region Méthodes
        //public void CalculerValeurTotale()
        //{
        //    if (Profil.Actuel != null)
        //    {
        //        decimal total = 0;
        //        foreach (var carte in Profil.Actuel.CollCartes)
        //        {
        //            total += carte.Quote?.Prix ?? 0;
        //        }
        //        ValeurTotale = total;
        //    }
        //}
        #endregion
    }
}
