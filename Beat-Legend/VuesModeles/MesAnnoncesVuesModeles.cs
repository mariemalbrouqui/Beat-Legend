using Beat_Legend.Modeles;
using Beat_Legend.Core.Modeles;
using Beat_Legend.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Beat_Legend.VuesModeles
{
    public partial class MesAnnoncesVuesModeles : ObservableObject
    {
        private readonly ServiceApi serviceApi = ServiceApi.Instance;

        public ObservableCollection<Annonce> Annonces { get; } = new();

        [ObservableProperty] private string argentUtilisateur = string.Empty;
        [ObservableProperty] private string message = string.Empty;
        [ObservableProperty] private bool estOccupe;

        public MesAnnoncesVuesModeles()
        {
            ArgentUtilisateur = Profil.Actuel?.Argent.ToString() ?? "0";
        }

        [RelayCommand]
        private async Task ChargerAsync()
        {
            if (EstOccupe) return;
            EstOccupe = true;
            Message = string.Empty;
            try
            {
                var annonces = await serviceApi.GetMesAnnoncesAsync();

                Annonces.Clear();
                foreach (var a in annonces)
                    Annonces.Add(a);

                if (Annonces.Count == 0)
                    Message = "Vous n'avez aucune annonce en cours.";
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

        [RelayCommand]
        private async Task AnnulerAsync(Annonce? annonce)
        {
            if (annonce == null || EstOccupe) return;

            EstOccupe = true;
            try
            {
                var erreur = await serviceApi.AnnulerAnnonceAsync(annonce.OffreId);
                if (erreur != null)
                {
                    Message = erreur;
                    return;
                }

                Annonces.Remove(annonce);
                await serviceApi.ChargerCollectionAsync();   // la carte revient dans la collection

                Message = Annonces.Count == 0
                    ? "Vous n'avez aucune annonce en cours."
                    : "Annonce supprimée.";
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
}
