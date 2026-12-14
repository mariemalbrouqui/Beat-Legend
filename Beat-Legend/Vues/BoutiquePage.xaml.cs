using Beat_Legend.VuesModeles;
using Beat_Legend.Core.Services;
using Beat_Legend.Services;

namespace Beat_Legend.Vues;

public partial class BoutiquePage : ContentPage
{
	public BoutiquePage()
	{
		InitializeComponent();
        BindingContext = new BoutiqueVuesModeles();
    }

    private async void Collection_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CollectionPage));
    }

    private async void Accueil_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AccueilPage");
    }

    private async void Vente_Clicked(object sender, EventArgs e)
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
    private async void MesAnnonces_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MesAnnoncesPage));
    }
    private void Picker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (BindingContext is not BoutiqueVuesModeles viewModel)
            return;

        var picker = (Picker)sender;

        switch (picker.SelectedIndex)
        {
            case 0:
                viewModel.Message = "Trié par nom";
                viewModel.TrierParNom();
                break;

            case 1:
                viewModel.Message = "Trié par prix croissant";
                viewModel.TrierParPrixCroissant();
                break;

            case 2:
                viewModel.Message = "Trié par prix décroissant";
                viewModel.TrierParPrixDecroissant();
                break;
        }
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

