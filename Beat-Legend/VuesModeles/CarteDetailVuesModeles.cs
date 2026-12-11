using Beat_Legend.Core.Modeles;
using Beat_Legend.Modeles;
using Beat_Legend.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Beat_Legend.VuesModeles
{
    public partial class CarteDetailVuesModeles : ObservableObject
    {
        [ObservableProperty] private ImageSource? image;
        [ObservableProperty] private Carte? carte;
        [ObservableProperty] private string rareteTexte = string.Empty;
        [ObservableProperty] private Color couleurRarete = Colors.Gray;
        [ObservableProperty] private int quantitePossedee;

        public void Charger(Carte c)
        {
            Carte = c;

            (RareteTexte, string hex) = c.Rarete?.ToLower() switch
            {
                "common" => ("Commun", "#9E9E9E"),
                "rare" => ("Rare", "#3768e6"),
                "epic" => ("Epic", "#FFD700"),
                "legendary" => ("Légendaire", "#784bd1"),
                _ => (c.Rarete ?? "Inconnue", "#999999")
            };

            CouleurRarete = Color.FromArgb(hex);

            QuantitePossedee = Profil.Actuel?.CollCartes.Count(x => x.Id == c.Id) ?? 0;

            _ = ChargerImageAsync(c);
        }

        private async Task ChargerImageAsync(Carte c)
        {
            var source = await ServiceImages.ObtenirAsync(c.ImageUrl);

            // Si l'utilisateur a changé de carte entre-temps, on ignore ce résultat
            if (Carte == c)
                Image = source;
        }
    }
}
