using Beat_Legend.VuesModeles;

namespace Beat_Legend.Vues;

public partial class ConnexionPageVue : ContentPage
{
    public ConnexionPageVue()
    {
        InitializeComponent();
        BindingContext = new ConnexionVuesModeles();   // relie la Vue au VueModèle
    }

    private async void Accueil_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AccueilPage));
    }
}