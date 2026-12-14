using Beat_Legend.Modeles;
using Beat_Legend.Core.Modeles;
using Beat_Legend.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Beat_Legend.VuesModeles
{
    public partial class AccueilVuesModeles : ObservableObject
    {
        #region Attributs
        [ObservableProperty]
        public string message;
        [ObservableProperty]
        private string nomCarte;

        [ObservableProperty]
        private string prixCarte;

        [ObservableProperty]
        private ImageSource? imageCarte;

        [ObservableProperty]
        private string argentUtilisateur;

        [ObservableProperty]
        private int nbNotifications;
        #endregion

        #region Constructeurs
        public AccueilVuesModeles()
        {
            ServiceNotificationsApi.Instance.StockChange += ActualiserNombreNotifications;
            ActualiserNombreNotifications();
            ChargerCartePlusChere();
            ChargerArgentProfil();
            ActualiserArgent();
        }
        #endregion

        #region Getters et Setters
        #endregion

        #region Méthodes
        private async void ChargerCartePlusChere()
        {
            try
            {
                var cartes = await ServiceApi.Instance.GetCartesAsync();
                Carte cartePlusChere = null;

                if (cartes == null)
                {
                    Message = "Aucune carte trouvée.";
                    return;
                }

                foreach (Carte carte in cartes)
                {
                    if (carte.Quote == null)
                        continue;

                    if (cartePlusChere == null ||
                        carte.Quote.Prix > cartePlusChere.Quote.Prix)
                    {
                        cartePlusChere = carte;
                    }
                }
                if (cartePlusChere != null)
                {
                    NomCarte = cartePlusChere.Nom;
                    PrixCarte = cartePlusChere.Quote.Prix.ToString();
                    ImageCarte = await ServiceImages.ObtenirAsync(cartePlusChere.ImageUrl);
                }
            }
            catch (Exception ex)
            {
                Message = $"Erreur : {ex.Message}";
            }
        }

        private void ActualiserNombreNotifications()
        {
            int nombre = ServiceNotificationsApi.Instance.NonLues.Count;

            if (MainThread.IsMainThread)
                NbNotifications = nombre;
            else
                MainThread.BeginInvokeOnMainThread(() => NbNotifications = nombre);
        }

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

        private void ActualiserArgent()
        {
            ArgentUtilisateur = Profil.Actuel?.Argent.ToString() ?? "0";
        }


        #endregion
    }
}
