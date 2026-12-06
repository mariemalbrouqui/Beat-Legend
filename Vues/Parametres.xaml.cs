using Beat_Legend.VuesModeles;

namespace Beat_Legend.Vues;

// Code-behind : il relie simplement la page à son ViewModel.
public partial class ParametresPage : ContentPage
{
    public ParametresPage()
    {
        InitializeComponent();

        // On utilise l'instance unique : la page et le reste de l'application
        // lisent exactement les mêmes réglages.
        BindingContext = ParametresVueModeles.Instance;
    }
}