using Beat_Legend.Modeles;
using Beat_Legend.Core.Modeles;
using Beat_Legend.Services;
using Beat_Legend.Core.Services;
using Beat_Legend.Vues;
using Beat_Legend.VuesModeles;


namespace Beat_Legend.Vues;


public partial class AccueilPage : ContentPage
{
    ServiceApi service = ServiceApi.Instance!;
    public AccueilPage()
    {
        InitializeComponent();
        BindingContext = new AccueilVuesModeles();
    }

    private async void Collection_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CollectionPage));
    }

    private async void Accueil_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AccueilPage");
    }

    private async void MiseEnVente_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MiseEnVentePage));
    }

    private void MenuButton_Clicked(object sender, EventArgs e)
    {
        MenuOverlay.IsVisible = true;
    }

    private void CloseMenu_Clicked(object sender, EventArgs e)
    {
        MenuOverlay.IsVisible = false;
    }

    private async void Profil_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ProfilPage));
    }

    private async void Deconnexion_Clicked(object sender, EventArgs e)
    {
        await ServiceApi.Instance!.SeDeconnecterAsync();
        await Shell.Current.GoToAsync("//ConnexionPage");
    }

    private async void Boutique_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(BoutiquePage));
    }

    private async void ModeEmploi_Clicked(object sender, EventArgs e)
    {
        MenuOverlay.IsVisible = false;

        await Navigation.PushAsync(new ModeEmploiPage());
    }

    private async void Cloche_Clicked(object sender, TappedEventArgs e)
    {
        string texte = "";

        foreach (var notification in ServiceNotificationsApi.Instance.NonLues)
        {
            texte += $"{notification.Title}\n";
            texte += $"{notification.Message}\n\n";
        }

        await DisplayAlert(
            "🔔 Notifications",
            string.IsNullOrWhiteSpace(texte)
                ? "Aucune notification."
                : texte,
            "Fermer");
    }

    private async void Parametre_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ParametresPage());
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is AccueilVuesModeles vm) vm.ActualiserArgent();
    }
}

