// ===================== IMPORTATIONS (using) =====================
using Beat_Legend.Services;                      // Pour utiliser ServiceApi et ServiceNotificationsApi
using Beat_Legend.Vues;
using CommunityToolkit.Mvvm.ComponentModel;      // Fournit ObservableObject (notification des changements à la vue)
using CommunityToolkit.Mvvm.Input;               // Fournit [RelayCommand] et IRelayCommand (les commandes des boutons)
using Microsoft.Maui.Controls;                   // Pour Shell (la navigation)

namespace Beat_Legend.VuesModeles;

// Ce ViewModel gère la page de CONNEXION (architecture MVVM) :
//   - la Vue (XAML) affiche les champs et le bouton, sans aucune logique ;
//   - ce ViewModel contient les données (Username, Password, Message...) et la logique de connexion ;
//   - le Modèle / Service (ServiceApi) parle à l'API.
//
// "ObservableObject" permet de prévenir la vue quand une propriété change (grâce à SetProperty).
// "partial" est obligatoire : le générateur de code de CommunityToolkit y ajoute du code
// (par exemple la commande SeConnecterCommand créée à partir de [RelayCommand]).
public partial class ConnexionVuesModeles : ObservableObject
{
    #region Attributs

    // Le service qui parle à l'API (on utilise l'instance unique, le "Singleton")
    // "readonly" : on ne peut plus changer la référence après sa création.
    private readonly ServiceApi serviceApi = ServiceApi.Instance;

    // --- Identifiant saisi par le joueur ---
    // Attribut privé + propriété publique : la vue est liée (binding) à la propriété.
    private string username = string.Empty;
    public string Username
    {
        get => username;
        // SetProperty change la valeur ET prévient la vue que la propriété a changé
        set => SetProperty(ref username, value);
    }

    // --- Mot de passe saisi par le joueur ---
    private string password = string.Empty;
    public string Password
    {
        get => password;
        set => SetProperty(ref password, value);
    }

    // --- Message affiché à l'écran (erreurs, consignes) ---
    private string message = string.Empty;
    public string Message
    {
        get => message;
        set => SetProperty(ref message, value);
    }

    // --- Indique qu'une connexion est en cours (appel réseau) ---
    private bool estOccupe;
    public bool EstOccupe
    {
        get => estOccupe;
        set
        {
            // SetProperty renvoie true seulement si la valeur a VRAIMENT changé
            if (SetProperty(ref estOccupe, value))
            {
                // EstDisponible dépend de EstOccupe : on prévient la vue qu'elle doit aussi se mettre à jour
                OnPropertyChanged(nameof(EstDisponible));

                // On demande à la commande de revérifier si elle peut s'exécuter
                // (sans effet ici car la commande n'a pas de condition CanExecute)
                (SeConnecterCommand as IRelayCommand)?.NotifyCanExecuteChanged();
            }
        }
    }
    #endregion

    #region Propriétés calculées
    // Propriété calculée : l'inverse de EstOccupe.
    // Elle sert à désactiver le bouton pendant l'appel réseau
    // (dans le XAML : IsEnabled="{Binding EstDisponible}").
    public bool EstDisponible => !EstOccupe;
    #endregion

    #region Méthodes

    // [RelayCommand] génère automatiquement une propriété SeConnecterCommand
    // (le nom de la méthode sans "Async", suivi de "Command").
    // C'est à cette commande que le bouton se lie dans le XAML :
    // Command="{Binding SeConnecterCommand}"
    [RelayCommand]
    private async Task SeConnecterAsync()
    {
        // 1. Si une connexion est déjà en cours, on ignore le clic.
        //    Ce "if" empêche un double clic de lancer deux connexions.
        if (EstOccupe)
            return;

        // 2. Vérifier que les deux champs sont remplis
        //    (IsNullOrWhiteSpace = vide, null ou seulement des espaces)
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            Message = "Saisissez les deux identifiants.";
            return;
        }

        // 3. Début de la connexion : on active l'état "occupé" et on efface l'ancien message
        EstOccupe = true;
        Message = string.Empty;

        try
        {
            // 4. Appeler l'API via le service.
            //    Trim() retire les espaces avant et après l'identifiant (le mot de passe est laissé tel quel).
            bool reussite = await serviceApi.SeConnecterAsync(
                Username.Trim(),
                Password);

            // Affichage dans la fenêtre Sortie de Visual Studio (utile pour déboguer)
            System.Diagnostics.Debug.WriteLine(
                $"Connexion réussie : {reussite}");

            // 5. Échec : on affiche un message et on arrête.
            //    Le "finally" plus bas remet quand même EstOccupe à false.
            if (!reussite)
            {
                Message = "Identifiants incorrects.";
                return;
            }

            // 6. Succès : effacer le mot de passe de la mémoire
            //    (la propriété met aussi l'écran à jour)
            Password = string.Empty;

           

            // 8. Réactiver le menu latéral (il était sans doute caché pendant la connexion)
            //    puis aller à la page d'accueil.
            //    "//" signifie : repartir de la racine de la navigation (on ne peut pas revenir en arrière).
            Shell.Current.FlyoutBehavior = FlyoutBehavior.Flyout;
            await Shell.Current.GoToAsync("//AccueilPage");
        }
        catch (Exception erreur)
        {
            // En cas de problème (pas de réseau, serveur arrêté...), on affiche le message de l'erreur
            Message = erreur.Message;
        }
        finally
        {
            // "finally" s'exécute TOUJOURS (succès, échec ou erreur) :
            // on remet l'état "occupé" à false pour réactiver le bouton.
            EstOccupe = false;
        }
    }

  

[RelayCommand]
private Task AllerVersInscriptionAsync() => Shell.Current.GoToAsync(nameof(InscriptionPage));

// Efface les champs de connexion.
// Utile quand le joueur se déconnecte et revient sur la page.
public void ReinitialiserChamps()
    {
        Username = string.Empty;
        Password = string.Empty;
        Message = string.Empty;
    }

    #endregion
}