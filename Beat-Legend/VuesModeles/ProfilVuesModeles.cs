using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using Beat_Legend.Modeles;
using Beat_Legend.Core.Modeles;
using Beat_Legend.Services;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Beat_Legend.VuesModeles
{
    public partial class ProfilVuesModeles : ObservableObject
    {
        #region Attributs
        [ObservableProperty]
        private decimal valeurTotale;
        [ObservableProperty]
        private string nomUtilisateur;

        [ObservableProperty]
        private string argentUtilisateur;
        public ObservableCollection<Vitrine> Vitrine { get; } = new();
        #endregion

        #region Constructeurs
        public ProfilVuesModeles()
        {
            ChargerProfil();
            CalculerValeurTotale();
            ChargerVitrine();
        }
        #endregion

        #region Getters et Setters
        #endregion

        #region Méthodes
        public void CalculerValeurTotale()
        {
            if (Profil.Actuel != null)
            {
                decimal total = 0;
                foreach (var carte in Profil.Actuel.CollCartes)
                {
                    total += carte.Quote?.Prix ?? 0;
                }
                ValeurTotale = total;
            }
        }

        private void ChargerProfil()
        {
            if (Profil.Actuel != null)
            {
                NomUtilisateur = Profil.Actuel.Nom;
                ArgentUtilisateur = Profil.Actuel.Argent.ToString();

                System.Diagnostics.Debug.WriteLine(
                    $"Nom = {NomUtilisateur}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine(
                    "Profil.Actuel est NULL");
            }
        }

        private void ChargerVitrine()
        {
            Vitrine.Clear();
            var ids = ServiceVitrine.Charger();

            for (int i = 0; i < ServiceVitrine.NbSlots; i++)
            {
                var carte = Profil.Actuel?.CollCartes.FirstOrDefault(c => c.Id == ids[i]);
                Vitrine.Add(new Vitrine { Index = i, Carte = carte });
            }
        }

        [RelayCommand]
        private async Task ChoisirCarteVitrineAsync(Vitrine? slot)
        {
            if (slot == null || Profil.Actuel == null) return;

            // une carte par nom, pas déjà placée dans une autre case
            var disponibles = Profil.Actuel.CollCartes
                .DistinctBy(c => c.Id)
                .Where(c => !Vitrine.Any(s => s != slot && s.Carte?.Id == c.Id))
                .OrderBy(c => c.Nom)
                .ToList();

            if (disponibles.Count == 0 && slot.EstVide)
            {
                await Shell.Current.DisplayAlert("Vitrine", "Vous n'avez aucune carte à exposer.", "OK");
                return;
            }

            var choix = await Shell.Current.DisplayActionSheet(
                "Carte favorite",
                "Annuler",
                slot.EstVide ? null : "Retirer",
                disponibles.Select(c => c.Nom).ToArray());

            if (choix == null || choix == "Annuler") return;

            slot.Carte = choix == "Retirer"
                ? null
                : disponibles.FirstOrDefault(c => c.Nom == choix);

            ServiceVitrine.Enregistrer(Vitrine);
        }

        #endregion
    }
}
