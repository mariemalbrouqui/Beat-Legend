using Beat_Legend.Modeles;
using Beat_Legend.Core.Modeles;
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

        public ObservableCollection<CarteVisuelle> MesCartes { get; } = new();

        [ObservableProperty] private CarteVisuelle? carteSelectionnee;
        [ObservableProperty] private string prixSaisi = string.Empty;
        [ObservableProperty] private string message = string.Empty;
        [ObservableProperty] private bool estOccupe;
        [ObservableProperty] private string argentUtilisateur = string.Empty;
        [ObservableProperty] private string destinataire = string.Empty;   // Identifiant du joueur qui reçoit
        [ObservableProperty] private string? messageCadeau;                // Message affiché pour le cadeau

        #endregion

        #region Constructeurs
        public MiseEnVenteVuesModeles()
        {
            if (Profil.Actuel == null) return;

            ArgentUtilisateur = Profil.Actuel.Argent.ToString();

            foreach (var carte in Profil.Actuel.CollCartes)
                MesCartes.Add(new CarteVisuelle(carte));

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

            if (string.IsNullOrEmpty(CarteSelectionnee.Carte.PositionId))
            {
                Message = "Carte introuvable dans votre collection.";
                return;
            }

            EstOccupe = true;
            Message = string.Empty;
            try
            {
                var erreur = await serviceApi.MettreEnVenteAsync(CarteSelectionnee.Carte.PositionId, prix);
                if (erreur != null)
                {
                    Message = erreur;
                    return;
                }

                var nom = CarteSelectionnee.Carte.Nom;

                // recharge la collection : la carte vendue n'est plus "owned"
                await serviceApi.ChargerCollectionAsync();

                MesCartes.Clear();
                foreach (var carte in Profil.Actuel!.CollCartes)
                    MesCartes.Add(new CarteVisuelle(carte));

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

        // Offre la carte sélectionnée à un autre joueur (même fonctionnement que MettreEnVenteAsync)
        [RelayCommand]
        private async Task OffrirAsync()
        {
            // Évite un double clic pendant l'appel réseau
            if (EstOccupe) return;

            // 1. Une carte doit être sélectionnée
            //    (la propriété s'appelle CarteSelectionnee, pas CarteChoisie)
            if (CarteSelectionnee == null)
            {
                MessageCadeau = "Sélectionnez une carte.";
                return;
            }

            // 2. Le destinataire doit être saisi
            if (string.IsNullOrWhiteSpace(Destinataire))
            {
                MessageCadeau = "Saisissez l'identifiant du joueur.";
                return;
            }

            // 3. La carte doit avoir un identifiant de position
            if (string.IsNullOrEmpty(CarteSelectionnee.Carte.PositionId))
            {
                MessageCadeau = "Carte introuvable dans votre collection.";
                return;
            }

            EstOccupe = true;
            MessageCadeau = string.Empty;
            try
            {
                // On garde le nom et le destinataire avant de vider les champs
                var nom = CarteSelectionnee.Carte.Nom;
                var destinataireNettoye = Destinataire.Trim();

                // 4. Envoyer le cadeau (méthode à ajouter dans ServiceApi : OffrirCarteAsync)
                var erreur = await serviceApi.OffrirCarteAsync(CarteSelectionnee.Carte.PositionId, destinataireNettoye);
                if (erreur != null)
                {
                    MessageCadeau = erreur;
                    return;
                }

                // 5. Recharger la collection : la carte offerte n'est plus à nous
                await serviceApi.ChargerCollectionAsync();

                // 6. Mettre à jour la liste affichée (comme pour la mise en vente)
                MesCartes.Clear();
                foreach (var carte in Profil.Actuel!.CollCartes)
                    MesCartes.Add(new CarteVisuelle(carte));

                CarteSelectionnee = null;
                Destinataire = string.Empty;
                MessageCadeau = $"{nom} a été offerte à {destinataireNettoye}.";
            }
            catch (UnauthorizedAccessException)
            {
                // Session expirée : retour à la connexion
                await Shell.Current.GoToAsync("//ConnexionPage");
            }
            catch (Exception ex)
            {
                MessageCadeau = ex.Message;
            }
            finally
            {
                EstOccupe = false;
            }
        }
        #endregion
    }
}