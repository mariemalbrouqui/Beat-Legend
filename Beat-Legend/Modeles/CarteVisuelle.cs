using System.ComponentModel;
using Beat_Legend.Core.Modeles;
using Beat_Legend.Services;

namespace Beat_Legend.Modeles;

public class CarteVisuelle : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private bool imageDemandee;
    private ImageSource? image;

    public Carte Carte { get; }

    public CarteVisuelle(Carte carte) => Carte = carte;

    public ImageSource? Image
    {
        get
        {
            if (!imageDemandee)
            {
                imageDemandee = true;
                _ = ChargerImageAsync();
            }
            return image;
        }
    }

    public Color CouleurRarete => Carte.Rarete?.ToLower() switch
    {
        "common" => Color.FromArgb("#9E9E9E"),
        "rare" => Color.FromArgb("#3768e6"),
        "epic" => Color.FromArgb("#784bd1"),
        "legendary" => Color.FromArgb("#FFD700"),
        _ => Color.FromArgb("#D9D9D9")
    };

    private async Task ChargerImageAsync()
    {
        var source = await ServiceImages.ObtenirAsync(Carte.ImageUrl);
        MainThread.BeginInvokeOnMainThread(() =>
        {
            image = source;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Image)));
        });
    }
}