
using Beat_Legend.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;

namespace Beat_Legend.VuesModeles;

public partial class ConnexionVuesModeles : ObservableObject
{
    #region Attributs
    private readonly ServiceApi serviceApi = ServiceApi.Instance;
    private string username = string.Empty;
    public string Username
    {
        get => username;
        set => SetProperty(ref username, value);
    }

    private string password = string.Empty;
    public string Password
    {
        get => password;
        set => SetProperty(ref password, value);
    }

    private string message = string.Empty;
    public string Message
    {
        get => message;
        set => SetProperty(ref message, value);
    }

    private bool estOccupe;
        public bool EstOccupe
    {
        get => estOccupe;
        set
        {
            if (SetProperty(ref estOccupe, value))
            {
                OnPropertyChanged(nameof(EstDisponible));
                (SeConnecterCommand as IRelayCommand)?.NotifyCanExecuteChanged();
            }
        }
    }
    #endregion

    #region Propriétés calculées
    public bool EstDisponible => !EstOccupe; // elle sert à désactiver le bouton pendant l'appel réseau.
    #endregion

    #region Méthodes
    [RelayCommand] // [RelayCommand]  génère une propirété SeConnecterCommand  à laquelle le bouton se liera. le if empêche un double clic de lancer deux connexions.


    private async Task SeConnecterAsync()
    {
        if (EstOccupe)
            return;

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            Message = "Saisissez les deux identifiants.";
            return;
        }

        EstOccupe = true;
        Message = string.Empty;

        try
        {
            bool reussite = await serviceApi.SeConnecterAsync(
                Username.Trim(),
                Password);

            System.Diagnostics.Debug.WriteLine(
                $"Connexion réussie : {reussite}");

            if (!reussite)
            {
                Message = "Identifiants incorrects.";
                return;
            }

            // Effacer le mot de passe (la propriété met aussi l'écran à jour)
            Password = string.Empty;
            await ServiceNotificationsApi.Instance.DemarrerNotifications();

            // Connexion réussie : on réactive le menu puis on va à l'accueil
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
    public void ReinitialiserChamps()
    {
        Username = string.Empty;
        Password = string.Empty;
        Message = string.Empty;
    }


}

    #endregion

