using Beat_Legend.Services;
using Beat_Legend.Vues;
using CommunityToolkit.Mvvm.Input;
using Beat_Legend.VuesModeles;

namespace Beat_Legend.VuesModeles
{
    public partial class DeconnexionVuesModeles 
    {
        [RelayCommand]
        private async Task SeDeconnecterAsync()
        {
            bool confirme = await Shell.Current.DisplayAlertAsync(
                "Déconnexion",
                "Êtes-vous sûr de vouloir vous déconnecter ?",
                "Oui",
                "Non");

            if (!confirme)
            {
                return;
            }

            SecureStorage.Default.Remove("token");
            await ServiceApi.Instance.SeDeconnecterAsync();
            Shell.Current.FlyoutIsPresented = false;
            Shell.Current.FlyoutBehavior = FlyoutBehavior.Disabled;
            await Shell.Current.GoToAsync($"//{nameof(ConnexionPageVue)}");
        }
    }
}
