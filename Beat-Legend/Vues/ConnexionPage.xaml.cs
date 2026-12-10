using Beat_Legend.VuesModeles;

namespace Beat_Legend.Vues;

public partial class ConnexionPage : ContentPage
{
    public ConnexionPage()
    {
        InitializeComponent();
        BindingContext = new ConnexionVuesModeles();   // relie la Vue au VueModèle
    }

    private async void Accueil_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AccueilPage));
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ConnexionVuesModeles vm)
            vm.ReinitialiserChamps();
    }
}


