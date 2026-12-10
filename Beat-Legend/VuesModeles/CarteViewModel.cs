
using Beat_Legend.Modeles;
using Beat_Legend.Core.Modeles;

namespace Beat_Legend.VueModeles;

public class CarteViewModel
{
    public Artiste Artiste { get; }
    public Rarete Rarete { get; }

    public string Description =>
        $"CARTE {Rarete.Nom.ToUpperInvariant()}";

    public CarteViewModel(Artiste artiste, Rarete rarete)
    {
        Artiste = artiste;
        Rarete = rarete;
    }
}
