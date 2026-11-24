using System;
using System.Threading.Tasks;
using Beat_Legend.Services;
using Beat_Legend.VuesModeles;
using Beat_Legend.Vues;
using Beat_Legend.Modeles;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Beat_Legend.VuesModeles;

   
    public partial class ConnexionVueModeles : ObservableObject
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

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                Message = "Saisissez les deux identifiants.";
                return;
            }

            EstOccupe = true;
            Message = string.Empty;

            try // On essaie la connexion , puis on vide le mots de passe et on navigue . 
            {
                // Appel au service d'authentification
                await serviceApi.SeConnecterAsync(username.Trim(), password);

                // Effacer le mot de passe en mémoire
                password = "";

                // Conserver AppShell actif afin que Shell.Current reste disponible.
                await Shell.Current.GoToAsync("//MainPage");
                
            }
            catch (Exception erreur) // le service lève une exception avec un message lisible , qu'on affiche directement.
            {
                Message = erreur.Message;
            }
            finally // on libère le bouton même en cas d'erreur
            {
                EstOccupe = false;
            }
        }

            [RelayCommand]
            private async Task AllerVersInscriptionAsync()
            {
                await Shell.Current.GoToAsync("InscriptionPage");
            }
        #endregion
    }

