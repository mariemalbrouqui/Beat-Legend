using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using Beat_Legend.Modeles;

namespace Beat_Legend.VuesModeles
{
    public partial class EchangeVuesModeles : ObservableObject
    {
        #region Attributs
        [ObservableProperty]
        private string argentUtilisateur;
        #endregion

        #region Constructeurs
        public EchangeVuesModeles()
        {
            ChargerArgentProfil();
        }
        #endregion

        #region Getters et Setters
        #endregion

        #region Méthodes
        private void ChargerArgentProfil()
        {
            if (Profil.Actuel != null)
            {
                ArgentUtilisateur = Profil.Actuel.Argent.ToString();
            }
            else
            {
                System.Diagnostics.Debug.WriteLine(
                    "Profil.Actuel est NULL");
            }
        }
        #endregion
    }
}
