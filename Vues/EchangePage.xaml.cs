using Beat_Legend.VuesModeles;
namespace Beat_Legend.Vues;

public partial class EchangePage : ContentPage
{
    public EchangePage()
    {
        InitializeComponent();
        BindingContext = new EchangeVuesModeles();
    }

    private async void Accueil_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AccueilPage");
    }

    private async void Collection_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CollectionPage));
    }

    private async void Valider_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(EchangeChoixPage));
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
}