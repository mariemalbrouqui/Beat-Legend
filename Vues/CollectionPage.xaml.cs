using Beat_Legend.VuesModeles;
using Beat_Legend.Modeles;
namespace Beat_Legend.Vues;

public partial class CollectionPage : ContentPage
{
    public CollectionPage()
	{
		InitializeComponent();
        BindingContext = new CollectionVuesModeles();
    }

	private async void Accueil_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AccueilPage));
    }

    private async void Echange_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(EchangePage));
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

}