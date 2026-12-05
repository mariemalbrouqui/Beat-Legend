
using Beat_Legend.VuesModeles;

namespace Beat_Legend.Vues;

public partial class MiseEnVentePage : ContentPage
{
    public MiseEnVentePage()
    {
        InitializeComponent();
        BindingContext = new MiseEnVenteVuesModeles();
    }

    // ================= RETOUR =================

    private async void Retour_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MesAnnoncesPage));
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
}
