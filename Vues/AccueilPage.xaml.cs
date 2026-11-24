using Beat_Legend.Vues;


namespace Beat_Legend.Vues;


public partial class AccueilPage : ContentPage
{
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

    //// =========================
    //// ENCHÈRE
    //// =========================

    //private async void Enchere_Clicked(object sender, EventArgs e)
    //{
    //    await DisplayAlert(
    //        "Enchère",
    //        "Ouverture des enchères",
    //        "OK");
    //}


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
}
