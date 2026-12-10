// ===================== IMPORTATIONS (using) =====================
using System.Text.RegularExpressions;            // Regex : vérifier qu'un texte respecte un format
using CommunityToolkit.Mvvm.ComponentModel;      // ObservableObject, [ObservableProperty]
using CommunityToolkit.Mvvm.Input;               // [RelayCommand]
using Beat_Legend.Services;                      // ServiceApi

namespace Beat_Legend.VuesModeles;

// ViewModel de la page d'INSCRIPTION (architecture MVVM) :
//   - la Vue (XAML) affiche les champs et les boutons, sans logique ;
//   - ce ViewModel vérifie les données saisies, puis demande au service de créer le compte ;
//   - le service (ServiceApi) envoie la demande à l'API.
//
// "partial" est obligatoire : le générateur de code de CommunityToolkit y ajoute
// automatiquement les propriétés et les commandes.
public partial class InscriptionPageVueModeles : ObservableObject
{
    // ===================== ATTRIBUTS =====================

    // Expression régulière qui décrit le format d'un identifiant valide :
    //   ^            début du texte
    //   [A-Za-z0-9_.-]   lettres, chiffres, tiret bas, point ou tiret
    //   {3,16}       entre 3 et 16 caractères
    //   $            fin du texte
    // "static readonly" : créée une seule fois pour tous, jamais modifiée.
    private static readonly Regex FormatIdentifiant = new("^[A-Za-z0-9_.-]{3,16}$");

    // Le service qui parle à l'API (instance unique, "Singleton")
    private readonly ServiceApi serviceApi = ServiceApi.Instance;

    // ===================== PROPRIÉTÉS LIÉES À LA VUE =====================
    // [ObservableProperty] transforme chaque champ privé en propriété publique
    // avec prévention automatique de la vue quand la valeur change.
    // Le champ "username" devient la propriété "Username" (même principe pour les autres).
    // C'est la version courte de ce qu'on écrit à la main avec get / set / SetProperty.

    [ObservableProperty] private string username = string.Empty;                  // Identifiant saisi
    [ObservableProperty] private string password = string.Empty;                  // Mot de passe saisi
    [ObservableProperty] private string confirmationMotDePasse = string.Empty;    // Mot de passe saisi une 2e fois
    [ObservableProperty] private string? messageErreur;   // Message affiché (erreur ou succès)
    [ObservableProperty] private string displayName = string.Empty;   // Nom d'affichage saisi

    // Indique qu'une inscription est en cours (appel réseau).
    // [NotifyPropertyChangedFor] : quand estOccupe change, la vue est aussi prévenue
    // que la propriété calculée EstDisponible a changé.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EstDisponible))]
    private bool estOccupe;

    // Propriété calculée : l'inverse de EstOccupe.
    // Elle sert à désactiver le bouton pendant l'appel réseau
    // (dans le XAML : IsEnabled="{Binding EstDisponible}").
    public bool EstDisponible => !EstOccupe;

    // ===================== COMMANDE D'INSCRIPTION =====================
    // [RelayCommand] génère la commande InscrireCommand à laquelle le bouton se lie.
    // CanExecute = nameof(PeutSInscrire) : la commande ne s'exécute que si PeutSInscrire() renvoie true.
    [RelayCommand(CanExecute = nameof(PeutSInscrire))]
    private async Task InscrireAsync()
    {
        // 1. Effacer l'ancien message
        MessageErreur = string.Empty;

        // ----- VÉRIFICATIONS FAITES SUR LE TÉLÉPHONE, AVANT D'APPELER L'API -----
        // Chaque contrôle qui échoue affiche un message et arrête la méthode (return).

        // 2. Format de l'identifiant (Trim retire les espaces avant et après)
        if (!FormatIdentifiant.IsMatch(Username.Trim()))
        {
            MessageErreur = "Identifiant : 3 à 16 caractères (lettres, chiffres, _ . -)";
            return;
        }

        // 3. Longueur du mot de passe
        if (Password.Length < 12)
        {
            MessageErreur = "Mot de passe : 12 caractères minimum";
            return;
        }

        // 4. Au moins une majuscule.
        //    Password est une suite de caractères : Any(char.IsUpper) teste
        //    "existe-t-il au moins un caractère majuscule ?"
        if (!Password.Any(char.IsUpper))
        {
            MessageErreur = "Le mot de passe doit contenir une majuscule";
            return;
        }

        // 5. Au moins une minuscule
        if (!Password.Any(char.IsLower))
        {
            MessageErreur = "Le mot de passe doit contenir une minuscule";
            return;
        }

        // 6. Au moins un chiffre
        if (!Password.Any(char.IsDigit))
        {
            MessageErreur = "Le mot de passe doit contenir un chiffre";
            return;
        }

        // 7. Au moins un caractère spécial.
        //    All(char.IsLetterOrDigit) teste "TOUS les caractères sont des lettres ou des chiffres ?"
        //    Si oui, il n'y a aucun caractère spécial : on refuse.
        if (Password.All(char.IsLetterOrDigit))
        {
            MessageErreur = "Le mot de passe doit contenir un caractère spécial";
            return;
        }

        // 8. Les deux saisies du mot de passe doivent être identiques
        if (Password != ConfirmationMotDePasse)
        {
            MessageErreur = "Les mots de passe ne correspondent pas";
            return;
        }
        // Nom d'affichage : obligatoire, 2 à 30 caractères
        var nomAffiche = DisplayName.Trim();
        if (nomAffiche.Length < 2 || nomAffiche.Length > 30)
        {
            MessageErreur = "Nom d'affichage : 2 à 30 caractères";
            return;
        }
        // ----- APPEL À L'API -----
        try
        {
            // 9. Passer en mode "occupé" (désactive le bouton)
            EstOccupe = true;

            // 10. Demander la création du compte.
            //     Le service renvoie null si tout s'est bien passé,
            //     sinon le message d'erreur de l'API.
            string? erreur = await serviceApi.InscrireAsync(Username.Trim(), Password, nomAffiche);

            // 11. "??" signifie : « si erreur est null, utiliser le texte de droite ».
            //     Donc : succès (null) -> message de réussite, sinon -> message de l'API.
            //     Le champ MessageErreur sert ici aux deux cas.
            MessageErreur = erreur ?? "Inscription réussie ! Vous pouvez maintenant vous connecter.";
        }
        finally
        {
            // "finally" s'exécute TOUJOURS (succès ou erreur) :
            // on remet l'état "occupé" à false pour réactiver le bouton.
            EstOccupe = false;
        }
    }

    // Condition d'exécution de la commande InscrireAsync :
    // on ne peut s'inscrire que si aucune inscription n'est déjà en cours.
    // Remarque : pour que la commande revérifie cette condition quand EstOccupe change,
    // il faudrait ajouter [NotifyCanExecuteChangedFor(nameof(InscrireCommand))] sur estOccupe.
    // Ici, c'est la propriété EstDisponible (liée à IsEnabled) qui désactive le bouton.
    private bool PeutSInscrire() => !EstOccupe;

    // ===================== NAVIGATION =====================
    // Commande pour revenir à la page précédente (la connexion).
    // ".." signifie : remonter d'une page dans la navigation Shell.
    // Task (sans async) : on renvoie directement la tâche de navigation.
    [RelayCommand]
    private Task AllerVersConnexionAsync() => Shell.Current.GoToAsync("..");
}