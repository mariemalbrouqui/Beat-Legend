
using Beat_Legend.VueModeles;

namespace Beat_Legend.Vues;

public partial class CarteView : ContentView
{
    private bool _isBackVisible;
    private bool _isAnimating;

    public void AjusterLargeurCarte(double largeur)
    {
        Card.WidthRequest = largeur;
    }

    private async void OnCardTapped(
        object? sender,
        TappedEventArgs e)
    {
        if (_isAnimating ||
            BindingContext is not CarteViewModel)
            return;

        _isAnimating = true;

        try
        {
            // Première moitié de l'animation
            await Card.RotateYTo(
                90,
                150,
                Easing.CubicIn);

            // On change la face affichée
            _isBackVisible = !_isBackVisible;

            FrontFace.IsVisible = !_isBackVisible;
            BackFace.IsVisible = _isBackVisible;

            // On positionne la carte pour terminer le retournement
            Card.RotationY = -90;

            // Deuxième moitié de l'animation
            await Card.RotateYTo(
                0,
                150,
                Easing.CubicOut);
        }
        finally
        {
            Card.RotationY = 0;
            _isAnimating = false;
        }
    }
}
