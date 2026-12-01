using Beat_Legend.Modeles;
using Beat_Legend.Services;
using Beat_Legend.Vues;


namespace Beat_Legend.Vues;


public partial class AccueilPage : ContentPage
{
    ServiceApi service = new ServiceApi();
    public AccueilPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private async void Collection_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CollectionPage));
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

    private async void Deconnexion_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ConnexionPage");
    }

    private async void ChargerCartePlusChere()
    {
        List<Carte> cartes = await service.GetCartesAsync();

        Carte cartePlusChere = null;

        foreach (Carte carte in cartes)
        {
            if (carte.Quote == null)
                continue;

            if (cartePlusChere == null ||
                carte.Quote.Prix > cartePlusChere.Quote.Prix)
            {
                cartePlusChere = carte;
            }
        }

        if (cartePlusChere != null)
        {
            NomCarteLabel.Text = cartePlusChere.Nom;
            PrixCarteLabel.Text = $"{cartePlusChere.Quote.Prix} {cartePlusChere.Quote.Currency}";
            ImageCarte.Source = cartePlusChere.ImageUrl;
        }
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
