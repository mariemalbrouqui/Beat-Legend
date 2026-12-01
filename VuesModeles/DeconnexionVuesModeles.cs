
using Beat_Legend.Services;
using Beat_Legend.Vues;
using CommunityToolkit.Mvvm.Input;

[RelayCommand]
private async Task SeDeconnecterAsync()
{
    bool confirme = await Shell.Current.DisplayAlertAsync(
        "Déconnexion",
        "Êtes-vous sûr de vouloir vous déconnecter ?",
        "Oui",
        "Non");

    if (!confirme)
        return;

    await ServiceApi.Instance.SeDeconnecterAsync();

    // Effacer les champs de la vraie instance
    ConnexionPage.ViewModel.ViderChamps();

    Shell.Current.FlyoutIsPresented = false;
    Shell.Current.FlyoutBehavior = FlyoutBehavior.Disabled;

    await Shell.Current.GoToAsync(
        $"//{nameof(ConnexionPage)}");
}
