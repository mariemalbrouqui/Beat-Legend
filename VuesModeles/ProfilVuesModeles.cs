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
        [ObservableProperty]
        private string nomUtilisateur;

        [ObservableProperty]
        private string argentUtilisateur;
        #endregion

        #region Constructeurs
        public ProfilVuesModeles()
        {
            ChargerProfil();
            CalculerValeurTotale();
        }
        #endregion

        #region Getters et Setters
        #endregion

        #region Méthodes
        public void CalculerValeurTotale()
        {
            if (Profil.Actuel != null)
            {
                decimal total = 0;
                foreach (var carte in Profil.Actuel.CollCartes)
                {
                    total += carte.Quote?.Prix ?? 0;
                }
                ValeurTotale = total;
            }
        }

        private void ChargerProfil()
        {
            if (Profil.Actuel != null)
            {
                NomUtilisateur = Profil.Actuel.Nom;
                ArgentUtilisateur = Profil.Actuel.Argent.ToString();

                System.Diagnostics.Debug.WriteLine(
                    $"Nom = {NomUtilisateur}");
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
