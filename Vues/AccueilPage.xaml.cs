using Beat_Legend.Modeles;
using Beat_Legend.Services;
using Beat_Legend.Vues;
using Beat_Legend.VuesModeles;


namespace Beat_Legend.Vues;


public partial class AccueilPage : ContentPage
{
    ServiceApi service = new ServiceApi();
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

}

    //// =========================
    //// BOUTIQUE
    //// =========================

    //private async void Boutique_Clicked(object sender, EventArgs e)
    //{
    //    await DisplayAlert(
    //        "Boutique",
    //        "Ouverture de la boutique",
    //        "OK");
    //}
