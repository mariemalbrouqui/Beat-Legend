using Beat_Legend.Modeles;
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
        private string imageCarte;
        #endregion

        #region Constructeurs
        public AccueilVuesModeles()
        {
            ChargerCartePlusChere();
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
                    ImageCarte = cartePlusChere.ImageUrl;
                }
            }
            catch (Exception ex)
            {
                Message = $"Erreur : {ex.Message}";
            }

            
        }
        #endregion
    }
}
