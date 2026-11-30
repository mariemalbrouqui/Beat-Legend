using Beat_Legend.Modeles;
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
        public ObservableCollection<Carte> CartesCommunes { get; set; } = new();

        public ObservableCollection<Carte> CartesRares { get; set; } = new();

        public ObservableCollection<Carte> CartesLegendaires { get; set; } = new();
        public ObservableCollection<Carte> CartesEpic { get; set; } = new();

        public ObservableCollection<Carte> CartesTriees { get; set; } = new();
        [ObservableProperty]
        public string message;

        [ObservableProperty]
        private decimal valeurTotale;
        #endregion

        #region Constructeurs
        public CollectionGeneraleVuesModeles()
        {
            _ = ChargerCartes();
        }
        #endregion

        #region Méthodes
        public async Task ChargerCartes()
        {

            var cartes = await ServiceApi.Instance.GetCartesAsync();

            if (cartes == null)
            {
                Message = "Aucune carte reçue";
                return;
            }

            ValeurTotale = 0;

            Message = $"Nombre de cartes : {cartes.Count}";

            foreach (var carte in cartes)
            {
                CartesTriees.Add(carte);
                switch (carte.Rarete.ToLower())//remplace un if
                {
                    case "common":
                        CartesCommunes.Add(carte);
                        break;

                    case "rare":
                        CartesRares.Add(carte);
                        break;

                    case "legendary":
                        CartesLegendaires.Add(carte);
                        break;

                    case "epic":
                        CartesEpic.Add(carte);
                        break;
                }
                if (carte.Quote != null)
                {
                    ValeurTotale += carte.Quote.Prix;
                }
            }
        }
        #endregion
    }
}
