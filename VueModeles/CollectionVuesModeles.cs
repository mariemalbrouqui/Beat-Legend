using Beat_Legend.Modeles;
using Beat_Legend.Services;
using Beat_Legend.Vues;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Beat_Legend.VuesModeles
{
    public partial class CollectionVuesModeles : ObservableObject
    {

        public ObservableCollection<Carte> Cartes { get; set; } = new();
        public ObservableCollection<Collection> Collections { get; }

        [ObservableProperty]
        public string message;

        public CollectionVuesModeles()
        {
            Collections = new ObservableCollection<Collection>();
            _ = ChargerCartes();
        }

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

        public async Task ChargerCartes()
        {
            var cartes = await ServiceApi.Instance.GetCartesAsync();

            if (cartes == null)
            {
                Message = "Aucune carte reçue";
                return;
            }

            Message = $"Nombre de cartes : {cartes.Count}";

            foreach (var carte in cartes)
            {
                Cartes.Add(carte);
                Message = $"Prix reçu : {carte.Prix}";
            }
        }
    }
}
