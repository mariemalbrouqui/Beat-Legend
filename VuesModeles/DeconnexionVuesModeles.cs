
using Beat_Legend.Services;
using Beat_Legend.Vues;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

public partial class SeDeconnecterVueModeles : ObservableObject
{
    [RelayCommand]
    private async Task SeDeconnecterAsync()
    {

        ServiceApi.Instance.SeDeconnecterAsync();

        await ServiceApi.Instance.SeDeconnecterAsync();

        Application.Current.MainPage = new NavigationPage(new ConnexionPage());
    }
}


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
            ServiceNotificationsApi.Instance.ArreterNotifications();

            SecureStorage.Default.Remove("token");
            await ServiceApi.Instance.SeDeconnecterAsync();
            Shell.Current.FlyoutIsPresented = false;
            Shell.Current.FlyoutBehavior = FlyoutBehavior.Disabled;
            await Shell.Current.GoToAsync($"//{nameof(ConnexionPage)}");
        }
    }
}

