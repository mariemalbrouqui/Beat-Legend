using Beat_Legend.VuesModeles;

namespace Beat_Legend.Vues;

public partial class ConnexionPage : ContentPage
{
    public ConnexionPage()
    {
        InitializeComponent();
        BindingContext = new ConnexionVueModeles();   // relie la Vue au VueModèle
    }
}