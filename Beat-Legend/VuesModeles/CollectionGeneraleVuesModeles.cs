using Beat_Legend.Modeles;
using Beat_Legend.Core.Modeles;
using Beat_Legend.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Beat_Legend.VueModeles
{
    public partial class CollectionGeneraleVuesModeles : ObservableObject
    {
        #region Attributs
        public ObservableCollection<CarteVisuelle> CartesCommunes { get; set; } = new();

        public ObservableCollection<CarteVisuelle> CartesRares { get; set; } = new();

        public ObservableCollection<CarteVisuelle> CartesLegendaires { get; set; } = new();
        public ObservableCollection<CarteVisuelle> CartesEpic { get; set; } = new();

        public ObservableCollection<CarteVisuelle> CartesTriees { get; set; } = new();
        [ObservableProperty]
        public string message;

        [ObservableProperty]
        private decimal valeurTotale;

        [ObservableProperty]
        private bool affichageParRarete = true;

        [ObservableProperty]
        private bool affichageTrie = false;

        [ObservableProperty]
        private string argentUtilisateur;
        #endregion

        #region Constructeurs
        public CollectionGeneraleVuesModeles()
        {
            _ = ChargerCartes();
            ChargerArgentProfil();
        }
        #endregion

        #region Méthodes

        public void TrierParNom()
        {
            AffichageParRarete = false;
            AffichageTrie = true;

            var cartesTriees = CartesTriees
                .OrderBy(c => c.Carte.Nom)
                .ToList();

            CartesTriees.Clear();

            foreach (var carte in cartesTriees)
            {
                CartesTriees.Add(carte);
            }
        }

        private void TrierCollection(List<Carte> nouvelleListe, ObservableCollection<Carte> collection)
        {
            collection.Clear();

            foreach (var carte in nouvelleListe)
            {
                collection.Add(carte);
            }
        }

        public void TrierParValeur()
        {
            AffichageParRarete = false;
            AffichageTrie = true;

            var cartesTriees = CartesTriees
                .OrderByDescending(c => c.Carte.Quote?.Prix ?? 0)
                .ToList();

            CartesTriees.Clear();

            foreach (var carte in cartesTriees)
            {
                CartesTriees.Add(carte);
            }
        }

        public void TrierParStyle()
        {
            AffichageParRarete = false;
            AffichageTrie = true;

            var cartesTriees = CartesTriees
                .OrderBy(c => c.Carte.Style)
                .ToList();

            CartesTriees.Clear();

            foreach (var carte in cartesTriees)
            {
                CartesTriees.Add(carte);
            }
        }

        public void TrierParRarete()
        {
            AffichageParRarete = true;
            AffichageTrie = false;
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

                ValeurTotale = 0;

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

                    ValeurTotale += carte.Quote?.Prix ?? 0;
                }
            }
            catch (Exception ex)
            {
                Message = $"Erreur : {ex.Message}";
            }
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
        #endregion
    }
}
