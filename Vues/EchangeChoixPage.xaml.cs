using Beat_Legend.VuesModeles;
namespace Beat_Legend.Vues;

public partial class EchangeChoixPage : ContentPage
{
    public EchangeChoixPage()
    {
        InitializeComponent();
        BindingContext = new EchangeChoixVuesModeles();
    }

    public async void Confirmer_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(EchangeFinalPage));
    }

    private void Profil_Clicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync(nameof(ProfilPage));
    }
}