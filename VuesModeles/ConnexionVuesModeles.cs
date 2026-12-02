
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
        Message = "";

        try
        {
            await serviceApi.SeConnecterAsync(
                Username.Trim(), Password);
            Password = "";
            await Application.Current!.Windows[0].Page!.Navigation.PushAsync(new AppShell());
        }

        catch (Exception erreur)
        {
            Message = erreur.Message;
        }
        finally
        {
            estOccupe = false;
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
