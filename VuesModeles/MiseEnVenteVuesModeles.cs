using Beat_Legend.Modeles;
using Beat_Legend.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace Beat_Legend.VuesModeles
{
    public partial class MiseEnVenteVuesModeles : ObservableObject
    {
        #region Attributs
        private readonly ServiceApi serviceApi = ServiceApi.Instance;

        public ObservableCollection<Carte> MesCartes { get; } = new();

        [ObservableProperty] private Carte? carteSelectionnee;
        [ObservableProperty] private string prixSaisi = string.Empty;
        [ObservableProperty] private string message = string.Empty;
        [ObservableProperty] private bool estOccupe;
        [ObservableProperty] private string argentUtilisateur = string.Empty;
        #endregion

        #region Constructeurs
        public MiseEnVenteVuesModeles()
        {
            if (Profil.Actuel == null) return;

            ArgentUtilisateur = Profil.Actuel.Argent.ToString();

            foreach (var carte in Profil.Actuel.CollCartes)
                MesCartes.Add(carte);

            if (MesCartes.Count == 0)
                Message = "Vous n'avez aucune carte à vendre.";
        }
        #endregion

        #region Getters/Setters
        #endregion

        #region Méthodes
        [RelayCommand]
        private async Task MettreEnVenteAsync()
        {
            if (EstOccupe) return;

            if (CarteSelectionnee == null)
            {
                Message = "Sélectionnez une carte.";
                return;
            }

            // accepte "12,5" et "12.5"
            var texte = PrixSaisi.Trim().Replace(',', '.');
            if (!decimal.TryParse(texte, NumberStyles.Number, CultureInfo.InvariantCulture, out var prix) || prix <= 0)
            {
                Message = "Saisissez un prix valide.";
                return;
            }

            if (string.IsNullOrEmpty(CarteSelectionnee.PositionId))
            {
                Message = "Carte introuvable dans votre collection.";
                return;
            }

            EstOccupe = true;
            Message = string.Empty;
            try
            {
                var erreur = await serviceApi.MettreEnVenteAsync(CarteSelectionnee.PositionId, prix);
                if (erreur != null)
                {
                    Message = erreur;
                    return;
                }

                var nom = CarteSelectionnee.Nom;

                // recharge la collection : la carte vendue n'est plus "owned"
                await serviceApi.ChargerCollectionAsync();

                MesCartes.Clear();
                foreach (var carte in Profil.Actuel!.CollCartes)
                    MesCartes.Add(carte);

                CarteSelectionnee = null;
                PrixSaisi = string.Empty;
                Message = $"{nom} est en vente à {prix:F2} MIC.";
            }
            catch (UnauthorizedAccessException)
            {
                await Shell.Current.GoToAsync("//ConnexionPage");
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
            finally
            {
                EstOccupe = false;
            }
        }
    }
        #endregion
}
