using Beat_Legend.Services;
using Beat_Legend.VuesModeles;

namespace Beat_Legend.Vues;

public partial class ProfilPage : ContentPage
{
	public ProfilPage()
	{
		InitializeComponent();
        BindingContext = new ProfilVuesModeles();
    }

    private async void Accueil_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AccueilPage");
    }

    private async void Vente_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MiseEnVentePage));
    }

    private async void MenuButton_Clicked(object sender, EventArgs e)
    {
        MenuOverlay.IsVisible = true;
    }

    private async void CloseMenu_Clicked(object sender, EventArgs e)
    {
        MenuOverlay.IsVisible = false;
    }

    private async void Collection_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CollectionPage));
    }

    private void Profil_Clicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync(nameof(ProfilPage));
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
    private async void Parametre_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ParametresPage());
    }

    private async void ModeEmploi_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ModeEmploiPage());
    }

}