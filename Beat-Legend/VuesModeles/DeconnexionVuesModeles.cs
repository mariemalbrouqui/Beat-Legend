// ===================== IMPORTATIONS (using) =====================
using Beat_Legend.Services;                      // ServiceApi et ServiceNotificationsApi
using Beat_Legend.Vues;                          // ConnexionPage (la page de connexion)
using CommunityToolkit.Mvvm.ComponentModel;      // ObservableObject
using CommunityToolkit.Mvvm.Input;               // [RelayCommand]
using Microsoft.Maui.Controls;                   // Shell, NavigationPage, Application
using Microsoft.Maui.Storage;                    // SecureStorage (stockage du jeton)


// =====================================================================
// PREMIÈRE CLASSE : ANCIENNE VERSION (probablement à supprimer)
// =====================================================================
// Remarques :
//  - elle est en dehors de tout "namespace" ;
//  - elle ne parle pas aux notifications et ne demande aucune confirmation ;
//  - elle change la page principale (MainPage) au lieu d'utiliser le Shell,
//    alors que votre application utilise la navigation Shell ("//ConnexionPage").
// La deuxième classe plus bas la remplace : si aucune page ne l'utilise, supprimez celle-ci.
public partial class SeDeconnecterVueModeles : ObservableObject
{
    // [RelayCommand] génère la commande SeDeconnecterCommand pour un bouton
    [RelayCommand]
    private async Task SeDeconnecterAsync()
    {
        // ATTENTION : la déconnexion est appelée DEUX fois.
        // La première fois, sans "await" : la méthode se lance mais on ne l'attend pas.
        // La deuxième fois, avec "await". Une seule ligne suffit (la deuxième).
        ServiceApi.Instance.SeDeconnecterAsync();

        await ServiceApi.Instance.SeDeconnecterAsync();

        // Remplace toute l'application par la page de connexion
        Application.Current.MainPage = new NavigationPage(new ConnexionPage());
    }
}


// =====================================================================
// DEUXIÈME CLASSE : LA VERSION À CONSERVER
// =====================================================================
namespace Beat_Legend.VuesModeles
{
    // ViewModel de la déconnexion (MVVM).
    // "partial" est obligatoire pour que [RelayCommand] puisse générer du code dans la classe.
    public partial class DeconnexionVuesModeles
    {
        // Génère automatiquement la propriété SeDeconnecterCommand
        // (nom de la méthode sans "Async", suivi de "Command"),
        // à laquelle le bouton ou l'élément de menu se lie dans le XAML :
        // Command="{Binding SeDeconnecterCommand}"
        [RelayCommand]
        private async Task SeDeconnecterAsync()
        {
            // 1. Demander confirmation au joueur avec une boîte de dialogue.
            //    La méthode renvoie true si le joueur clique sur "Oui", false pour "Non".
            bool confirme = await Shell.Current.DisplayAlertAsync(
                "Déconnexion",                                      // Titre
                "Êtes-vous sûr de vouloir vous déconnecter ?",      // Message
                "Oui",                                              // Bouton d'acceptation
                "Non");                                             // Bouton d'annulation

            // 2. Si le joueur a refusé, on ne fait rien
            if (!confirme)
            {
                return;
            }

            // 3. Arrêter la vérification des notifications (le minuteur de 30 secondes).
            //    À faire AVANT de supprimer le jeton, sinon le minuteur pourrait
            //    appeler l'API sans être connecté.
            await ServiceNotificationsApi.Instance.ArreterNotificationsAsync();

            // 4. Supprimer le jeton d'accès enregistré.
            //    (Cette ligne est en fait redondante : ServiceApi.SeDeconnecterAsync()
            //    le supprime déjà, mais cela ne gêne pas.)
            SecureStorage.Default.Remove("token");

            // 5. Déconnexion côté service : retire le jeton des requêtes
            //    et supprime les jetons enregistrés.
            await ServiceApi.Instance.SeDeconnecterAsync();

            // 6. Fermer le menu latéral s'il est ouvert...
            Shell.Current.FlyoutIsPresented = false;

            // 7. ...et le désactiver, pour que le joueur non connecté ne puisse pas l'ouvrir
            //    (il sera réactivé à la prochaine connexion, dans ConnexionVuesModeles).
            Shell.Current.FlyoutBehavior = FlyoutBehavior.Disabled;

            // 8. Retourner à la page de connexion.
            //    "//" signifie : repartir de la racine de la navigation (on ne peut pas revenir en arrière).
            //    nameof(ConnexionPage) donne le texte "ConnexionPage" : le nom de la route de la page.
            await Shell.Current.GoToAsync($"//{nameof(ConnexionPage)}");
        }
    }
}