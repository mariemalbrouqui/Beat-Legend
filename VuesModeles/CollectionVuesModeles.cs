using Beat_Legend.Modeles;
using Beat_Legend.Services;
using Beat_Legend.Vues;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Beat_Legend.VuesModeles
{
    public partial class CollectionVuesModeles : ObservableObject
    {
        #region Attributs
        public ObservableCollection<Carte> CartesCommunes { get; set; } = new ();

        public ObservableCollection<Carte> CartesRares { get; set; } = new();

        public ObservableCollection<Carte> CartesLegendaires { get; set; } = new();
        public ObservableCollection<Carte> CartesEpic { get; set; } = new();

        public ObservableCollection<Carte> CartesTriees { get; set; } = new();

        public ObservableCollection<Collection> Collections { get; }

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
        public CollectionVuesModeles()
        {
            ChargerArgentProfil();
        }
        //public CollectionVuesModeles()
        //{
        //    Collections = new ObservableCollection<Collection>();
        //    _ = ChargerCartesPossedees();
        //}
        #endregion

        #region Méthodes
        [RelayCommand]

        public async Task OuvrirCollectionAsync(Collection? collection)
        {
            if (collection is null)
            {
                message = "Vous n'avez pas encore de carte";
                return;
            }
            var paramètres = new ShellNavigationQueryParameters
            {
                { "Collection", collection }
            };
            await Shell.Current.GoToAsync(nameof(CollectionPage), paramètres);
        }

       

        public void TrierParNom()
        {
            AffichageParRarete = false;
            AffichageTrie = true;

            var cartesTriees = CartesTriees
                .OrderBy(c => c.Nom)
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
                .OrderByDescending(c => c.Quote?.Prix ?? 0)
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
                .OrderBy(c => c.Style)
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

        //public async Task ChargerCartesPossedees() 
        //{
        //    var cartes = Session.ProfilConnecte.CollCartes;

        //    CartesCommunes.Clear();
        //    CartesRares.Clear();
        //    CartesEpic.Clear();
        //    CartesLegendaires.Clear();
        //    CartesTriees.Clear();

        //    foreach (var carte in cartes)
        //    {
        //        CartesTriees.Add(carte);
        //        switch (carte.Rarete.ToLower())
        //        {
        //            case "common":
        //                CartesCommunes.Add(carte);
        //                break;

        //            case "rare":
        //                CartesRares.Add(carte);
        //                break;

        //            case "epic":
        //                CartesEpic.Add(carte);
        //                break;

        //            case "legendary":
        //                CartesLegendaires.Add(carte);
        //                break;
        //        }
        //    }
        //}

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
