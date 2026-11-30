
using Beat_Legend.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Beat_Legend.VuesModeles;

public partial class ConnexionVuesModeles : ObservableObject
{
    private readonly ServiceApi serviceApi = ServiceApi.Instance;

    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    private string message = string.Empty;

    public string Message
    {
        get => message;
        set => SetProperty(ref message, value);
    }

    private bool estOccupe;

    [ObservableProperty]
    private bool motDePasseVisible;

    public bool MotDePasseMasque => !motDePasseVisible;

    partial void OnMotDePasseVisibleChanged(bool value)
    {
        OnPropertyChanged(nameof(MotDePasseMasque));
    }

    [RelayCommand]
    private void ChangerVisibiliteMotDePasse()
    {
        MotDePasseVisible = !MotDePasseVisible;
    }

    public bool EstOccupe
    {
        get => estOccupe;
        set
        {
            if (SetProperty(ref estOccupe, value))
            {
                OnPropertyChanged(nameof(EstDisponible));
                SeConnecterCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public bool EstDisponible => !EstOccupe;

    [RelayCommand]
    private async Task SeConnecterAsync()
    {
        if (EstOccupe)
            return;

        if (string.IsNullOrWhiteSpace(Username) ||
            string.IsNullOrWhiteSpace(Password))
        {
            Message = "Saisissez les deux identifiants.";
            return;
        }

        EstOccupe = true;
        Message = string.Empty;

        try
        {
            bool reussite = await serviceApi.SeConnecterAsync(
                Username.Trim(), Password);

            if (!reussite)
            {
                Message = "Identifiants incorrects.";
                return;
            }

            Password = string.Empty;

            Shell.Current.FlyoutBehavior = FlyoutBehavior.Flyout;
            await Shell.Current.GoToAsync("//AccueilPage");
        }
        catch (Exception erreur)
        {
            Message = erreur.Message;
        }
        finally
        {
            EstOccupe = false;
        }
    }

    // Effacer les champs de connexion
    public void ViderChamps()
    {
        Username = string.Empty;
        Password = string.Empty;
        Message = string.Empty;
    }
}
