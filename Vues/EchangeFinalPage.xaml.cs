using Beat_Legend.VuesModeles;
namespace Beat_Legend.Vues;

public partial class EchangeFinalPage : ContentPage
{
    public EchangeFinalPage()
    {
        InitializeComponent();
        BindingContext = new EchangeFinalVuesModeles();
    }

    private async void RefuserEchange_Clicked(object sender, EventArgs e)
    {

        await Shell.Current.GoToAsync(nameof(EchangeChoixPage));
    }

    private async void Annuler_Clicked(object sender, EventArgs e)
    {


        bool confirmation = await DisplayAlert(
            "Confirmation",
            "Voulez-vous vraiment refuser cet échange ?",
            "Oui",
            "Non");

        if (confirmation)
        {
            await Shell.Current.GoToAsync(nameof(EchangePage)); ;

        }

    }
}