using Beat_Legend.Modeles;
using Beat_Legend.Core.Modeles;
using Beat_Legend.VuesModeles;

namespace Beat_Legend.Vues;

public partial class CarteDetailPage : ContentPage, IQueryAttributable
{
    private readonly CarteDetailVuesModeles vm = new();

    public CarteDetailPage()
    {
        InitializeComponent();
        BindingContext = vm;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Carte", out var valeur) && valeur is Carte carte)
            vm.Charger(carte);
    }

    private async void Retour_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CollectionGeneralePage));
    }
}