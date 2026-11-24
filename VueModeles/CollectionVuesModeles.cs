using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text;
using Beat_Legend.Vues;
using Beat_Legend.Modeles;


namespace Beat_Legend.VuesModeles
{
    public partial class CollectionVuesModeles : ObservableObject
    {
        public ObservableCollection<Collection> Collections { get; }

        [ObservableProperty]
        public string message;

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
    }
}
