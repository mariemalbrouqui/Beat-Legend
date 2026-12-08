namespace Beat_Legend.Vues;

public partial class ModeEmploiPage : ContentPage
{
	public ModeEmploiPage()
	{
		InitializeComponent();

	}
    private async void Retour_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AccueilPage");
    }

}
