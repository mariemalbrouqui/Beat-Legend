using Beat_Legend.VuesModeles;

namespace Beat_Legend.Vues;

public partial class ConnexionPage : ContentPage
{
    public static ConnexionVuesModeles ViewModel { get; } = new();

    public ConnexionPage()
    {
        InitializeComponent();
        BindingContext = ViewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ViewModel.ViderChamps();
    }
}


