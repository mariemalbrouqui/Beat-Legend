using Beat_Legend.Core.Modeles;
using Beat_Legend.Modeles;
using Beat_Legend.Services;
using Beat_Legend.VueModeles;
using Beat_Legend.VuesModeles;

namespace Beat_Legend.Vues;

public partial class CollectionGeneralePage : ContentPage
{
	public CollectionGeneralePage()
	{
		InitializeComponent();
        BindingContext = new CollectionGeneraleVuesModeles();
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

    private async void MesCartes_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CollectionPage));
    }

    private async void Catalogue_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CollectionGeneralePage));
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

    private async void Carte_Tapped(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: CarteVisuelle visuelle })
        {
            await Shell.Current.GoToAsync(nameof(CarteDetailPage),
                new ShellNavigationQueryParameters { { "Carte", visuelle.Carte } });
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

    private void Picker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (BindingContext is not CollectionGeneraleVuesModeles viewModel)
            return;

        var picker = (Picker)sender;

        switch (picker.SelectedItem?.ToString())
        {
            case "Nom":
                viewModel.Message = "Trié par nom";
                viewModel.TrierParNom();
                break;

            case "Genre musical":
                viewModel.Message = "Trié par genre musical";
                viewModel.TrierParStyle();
                break;

            case "Valeur":
                viewModel.Message = "Trié par valeur";
                viewModel.TrierParValeur();
                break;

            case "Rareté":
                viewModel.Message = "Trié par rareté";
                viewModel.TrierParRarete();
                break;
        }
    }
}