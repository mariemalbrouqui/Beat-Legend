using Beat_Legend.Services;
using Beat_Legend.VuesModeles;

namespace Beat_Legend.Vues;

public partial class MesAnnoncesPage : ContentPage
{
    public MesAnnoncesPage()
    {
        InitializeComponent();
        BindingContext = new MesAnnoncesVuesModeles();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is MesAnnoncesVuesModeles vm)
            vm.ChargerCommand.Execute(null);
    }

    // ================= MENU =================

    private void MenuButton_Clicked(object sender, EventArgs e)
    {
        MenuOverlay.IsVisible = true;
    }

    private void CloseMenu_Clicked(object sender, EventArgs e)
    {
        MenuOverlay.IsVisible = false;
    }

    // ================= NAVIGATION =================

    private async void Collection_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CollectionPage));
    }

    private async void Vente_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MiseEnVentePage));
    }

    private async void Accueil_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AccueilPage");
    }

    private async void Boutique_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(BoutiquePage));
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

    // ================= NOUVELLE ANNONCE =================

    private async void NouvelleAnnonce_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MiseEnVentePage));
    }

    // ================= RETOUR =================

    private async void Retour_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MesAnnoncesPage));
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

