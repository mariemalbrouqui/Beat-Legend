using Beat_Legend.Core.Modeles;
using Beat_Legend.Modeles;
using Beat_Legend.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Beat_Legend.VuesModeles
{
    public partial class BoutiqueVuesModeles : ObservableObject
    {
        #region Attributs
        private readonly ServiceApi serviceApi = ServiceApi.Instance;
        private string? reservationId;
        private ObservableCollection<Carte> cartesEnVente = new();

        public ObservableCollection<CarteVisuelle> CartesCommunes { get; set; } = new();

        public ObservableCollection<CarteVisuelle> CartesRares { get; set; } = new();

        public ObservableCollection<CarteVisuelle> CartesLegendaires { get; set; } = new();
        public ObservableCollection<CarteVisuelle> CartesEpic { get; set; } = new();
        public ObservableCollection<CarteVisuelle> CartesTriees { get; set; } = new();
        private string? ordreId;


        [ObservableProperty]
        private string argentUtilisateur = string.Empty;

        [ObservableProperty]
        private string message = string.Empty;

        [ObservableProperty]
        private bool estOccupe;

        [ObservableProperty]
        private bool affichageTrie = false;

        [ObservableProperty]
        private bool donneesPerimees;

        [ObservableProperty]
        private string etatDonnees = "Chargement des données...";

        #endregion

        #region Constructeurs
        public BoutiqueVuesModeles()
        {
              ActualiserArgent();
            _ = ChargerCatalogueAsync();
        }


        #endregion

        #region Getters/Setters
        public ObservableCollection<Carte> CartesEnVente { get => cartesEnVente; set => cartesEnVente = value; }
        #endregion

        #region Méthodes
        private void ActualiserArgent()
        {
           ArgentUtilisateur = Profil.Actuel?.Argent.ToString() ?? "0";
        }

        private void ActualiserEtatDonnees()
        {
            DonneesPerimees = serviceApi.CartesPerimees;

            if (serviceApi.DerniereMajCartesUtc is DateTime derniereMaj)
            {
                var dateLocale = derniereMaj.ToLocalTime().ToString("dd/MM/yyyy à HH:mm");
                EtatDonnees = DonneesPerimees
                    ? $"⚠ Données périmées — dernière mise à jour : {dateLocale}"
                    : $"Cours du catalogue actualisés : {dateLocale}";
            }
            else
            {
                EtatDonnees = "Aucune donnée de catalogue disponible.";
            }
        }

        [RelayCommand]
        private async Task ChargerCatalogueAsync()
        {
            if (EstOccupe) return;
            EstOccupe = true;
            try
            {
                var cartes = await serviceApi.GetCartesAsync() ?? new();
                ActualiserEtatDonnees();
                CartesEnVente.Clear();
                Message = "Recherche des offres...";

                // 5 cartes vérifiées à la fois, pour ne pas surcharger l'API
                foreach (var lot in cartes.Chunk(5))
                {
                    var resultats = await Task.WhenAll(lot.Select(async carte =>
                    {
                        var offres = await serviceApi.GetOffresAsync(carte.Id);
                        return (carte, enVente: offres.Count > 0);
                    }));

                    foreach (var r in resultats.Where(r => r.enVente))
                        CartesEnVente.Add(r.carte);
                }

                Message = CartesEnVente.Count == 0
                    ? "Aucune carte en vente."
                    : $"{CartesEnVente.Count} carte(s) en vente.";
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

        [RelayCommand(AllowConcurrentExecutions = true)]
        private async Task AcheterAsync(Carte? carte)
        {
            if (carte == null || EstOccupe) return;

            EstOccupe = true;
            Message = string.Empty;
            try
            {
                var offres = await serviceApi.GetOffresAsync(carte.Id);
                if (offres.Count == 0)
                {
                    Message = "Aucune offre disponible pour cette carte.";
                    return;
                }

                var choix = offres
                    .Select((o, i) => $"{i + 1}. {o.Price:F2} MIC - {o.Seller}")
                    .ToArray();

                var reponse = await Shell.Current.DisplayActionSheet(
                    "Choisissez une offre", "Annuler", null, choix);

                int index = Array.IndexOf(choix, reponse);
                if (index < 0) return;   // Annulé

                var offre = offres[index];
                if (Profil.Actuel != null && Profil.Actuel.Argent < offre.Price)
                {
                    Message = "Solde insuffisant.";
                    return;
                }

                var erreur = await serviceApi.AcheterOffreAsync(offre.Id);
                if (erreur != null)
                {
                    Message = erreur;
                    return;
                }

                await serviceApi.ChargerCollectionAsync();
                ActualiserArgent();
                Message = $"{carte.Nom} ajoutée à votre collection !";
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

        public async Task ChargerCartes()
        {
            try
            {
                CartesCommunes.Clear();
                CartesRares.Clear();
                CartesEpic.Clear();
                CartesLegendaires.Clear();
                CartesTriees.Clear();

                var cartes = await ServiceApi.Instance.GetCartesAsync();

                if (cartes == null)
                {
                    Message = "Aucune carte reçue";
                    return;
                }


                foreach (var carte in cartes)
                {
                    CartesTriees.Add(new CarteVisuelle(carte));

                    switch (carte.Rarete.ToLower())
                    {
                        case "common":
                            CartesCommunes.Add(new CarteVisuelle(carte));
                            break;

                        case "rare":
                            CartesRares.Add(new CarteVisuelle(carte));
                            break;

                        case "epic":
                            CartesEpic.Add(new CarteVisuelle(carte));
                            break;

                        case "legendary":
                            CartesLegendaires.Add(new CarteVisuelle(carte));
                            break;
                    }

                }
            }
            catch (Exception ex)
            {
                Message = $"Erreur : {ex.Message}";
            }
        }
        private void Retrier(IEnumerable<Carte> triees)
        {
            var liste = triees.ToList();   // ToList() obligatoire : Clear() vide la source sinon
            CartesEnVente.Clear();
            foreach (var carte in liste)
                CartesEnVente.Add(carte);
        }

        public void TrierParNom()
        {
            Retrier(CartesEnVente.OrderBy(c => c.Nom));
        }

        public void TrierParPrixCroissant()
        {
            Retrier(CartesEnVente.OrderBy(c => c.Quote?.Prix ?? 0));
        }

        public void TrierParPrixDecroissant()
        {
            Retrier(CartesEnVente.OrderByDescending(c => c.Quote?.Prix ?? 0));
        }

        [RelayCommand]
        private async Task ReserverAsync(CarteVisuelle? element)
        {
            if (element == null || EstOccupe) return;
            EstOccupe = true;
            try
            {
                var offres = await serviceApi.GetOffresAsync(element.Carte.Id);
                if (offres.Count == 0) { Message = "Aucune offre disponible."; return; }

                var resultat = await serviceApi.ReserverOffreAsync(offres[0].Id); // la moins chère
                if (!resultat.Succes) { Message = resultat.Erreur!; return; }

                if (resultat.Donnees is JsonElement json && json.TryGetProperty("id", out var id))
                    reservationId = id.ToString();
                Message = $"{element.Carte.Nom} réservée 5 minutes.";
            }
            catch (Exception ex) { Message = ex.Message; }
            finally { EstOccupe = false; }
        }

        [RelayCommand]
        private async Task AnnulerReservationAsync()
        {
            if (reservationId == null) { Message = "Aucune réservation à annuler."; return; }
            try
            {
                var erreur = await serviceApi.AnnulerReservationAsync(reservationId);
                Message = erreur ?? "Réservation annulée.";
                if (erreur == null) reservationId = null;
            }
            catch (Exception ex) { Message = ex.Message; }
        }
        [RelayCommand]
        private async Task GererOrdreAsync(CarteVisuelle? element)
        {
            if (element == null) return;
            var page = Shell.Current;
            try
            {
                var action = await page.DisplayActionSheet("Ordre conditionnel", "Annuler", null,
                    "Créer", "Voir", "Modifier", "Supprimer");

                if (action == "Voir")
                {
                    var liste = await serviceApi.GetOrdresConditionnelsAsync();
                    await page.DisplayAlert("Mes ordres", liste?.ToString() ?? "Aucun", "OK");
                }
                else if (action == "Créer")
                {
                    var type = await page.DisplayPromptAsync("Ordre", "Type d'ordre ?");
                    if (string.IsNullOrWhiteSpace(type)) return;
                    var seuil = await DemanderSeuilAsync();
                    if (seuil == null) return;

                    // votre exemplaire, utile pour un ordre de vente
                    var copie = Profil.Actuel?.CollCartes
                        .FirstOrDefault(c => c.Id == element.Carte.Id)?.PositionId;
                    if (copie != null && !await page.DisplayAlert("Ordre", "Joindre mon exemplaire ?", "Oui", "Non"))
                        copie = null;

                    var r = await serviceApi.CreerOrdreConditionnelAsync(type, element.Carte.Id, copie, seuil.Value);
                    if (r.Succes && r.Donnees is JsonElement json && json.TryGetProperty("id", out var id))
                        ordreId = id.ToString();
                    await page.DisplayAlert("Résultat", r.Erreur ?? r.Donnees?.ToString() ?? "Ordre créé", "OK");
                }
                else if (action is "Modifier" or "Supprimer")
                {
                    if (ordreId == null) { Message = "Créez d'abord un ordre."; return; }

                    string? erreur;
                    if (action == "Modifier")
                    {
                        var seuil = await DemanderSeuilAsync();
                        if (seuil == null) return;
                        erreur = await serviceApi.ModifierOrdreConditionnelAsync(ordreId, seuil, null);
                    }
                    else
                    {
                        erreur = await serviceApi.SupprimerOrdreConditionnelAsync(ordreId);
                        if (erreur == null) ordreId = null;
                    }
                    Message = erreur ?? "Opération réussie.";
                }
            }
            catch (Exception ex) { Message = ex.Message; }
        }

        private async Task<decimal?> DemanderSeuilAsync()
        {
            var texte = await Shell.Current.DisplayPromptAsync("Ordre", "Seuil de prix ?", keyboard: Keyboard.Numeric);
            return decimal.TryParse(texte?.Replace(',', '.'), NumberStyles.Number,
                CultureInfo.InvariantCulture, out var v) && v > 0 ? v : null;
        }
        #endregion

    }

}
