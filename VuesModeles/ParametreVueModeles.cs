// ===================== IMPORTATIONS (using) =====================
using CommunityToolkit.Mvvm.ComponentModel;      // ObservableObject, OnPropertyChanged
using CommunityToolkit.Mvvm.Input;               // [RelayCommand]
using Microsoft.Maui.ApplicationModel;           // AppInfo (ouvrir les réglages du téléphone)
using Microsoft.Maui.Controls;                   // Application, AppTheme
using Microsoft.Maui.Storage;                    // Preferences : petite sauvegarde sur le téléphone
using Plugin.LocalNotification;                  // Demande de permission pour les notifications

namespace Beat_Legend.VuesModeles;

// UNE SEULE CLASSE pour les paramètres :
//   - elle garde les réglages sur le téléphone (Preferences) ;
//   - elle sert de ViewModel à la page Paramètres (les Switch s'y lient) ;
//   - elle est lisible partout dans l'application grâce à "Instance"
//     (Singleton, comme ServiceApi.Instance et StockNotifications.Instance).
//
// Chaque propriété lit et écrit directement dans les Preferences : il n'y a donc
// qu'une seule valeur, toujours à jour, que ce soit la page ou le service qui la lise.
// Les réglages sont liés au TÉLÉPHONE (pas au joueur) : ils restent après une déconnexion.
public partial class ParametresVueModeles : ObservableObject
{
    // Une seule instance pour toute l'application
    public static ParametresVueModeles Instance { get; } = new();

    // Noms des clés dans les Preferences (des constantes évitent les fautes de frappe)
    private const string CleNotifications = "param_notifications";
    private const string CleModeSombre = "param_mode_sombre";
    private const string CleModeSilencieux = "param_mode_silencieux";

    // ===================== NOTIFICATIONS =====================
    // Quand c'est false, l'application n'affiche plus de notification sur le téléphone
    // (la cloche continue de se remplir). Par défaut : true.
    public bool NotificationsActives
    {
        get => Preferences.Default.Get(CleNotifications, true);
        set
        {
            // Rien à faire si la valeur ne change pas
            if (value == NotificationsActives)
            {
                return;
            }

            Preferences.Default.Set(CleNotifications, value);
            OnPropertyChanged();   // prévient la vue (le nom de la propriété est trouvé automatiquement)

            // Si le joueur les active, on s'assure que le téléphone les autorise aussi
            if (value)
            {
                _ = DemanderPermissionAsync();
            }
        }
    }
    
    // ===================== MODE NUIT =====================
    // Par défaut : false (clair).
    public bool ModeSombre
    {
        get => Preferences.Default.Get(CleModeSombre, false);
        set
        {
            if (value == ModeSombre)
            {
                return;
            }

            Preferences.Default.Set(CleModeSombre, value);
            OnPropertyChanged();

            // Changer l'apparence de toute l'application tout de suite
            AppliquerTheme();
        }
    }

    // ===================== MODE SILENCIEUX =====================
    // Les notifications s'affichent sans son. Par défaut : false.
    public bool ModeSilencieux
    {
        get => Preferences.Default.Get(CleModeSilencieux, false);
        set
        {
            if (value == ModeSilencieux)
            {
                return;
            }

            Preferences.Default.Set(CleModeSilencieux, value);
            OnPropertyChanged();
        }
    }

    // ===================== MÉTHODES =====================

    // Applique le thème choisi à toute l'application.
    // À appeler au démarrage (constructeur de App) et à chaque changement du réglage.
    public void AppliquerTheme()
    {
        if (Application.Current == null)
        {
            return;
        }

        // On NE suit PAS le thème du téléphone : l'application reste en mode clair
        // tant que le joueur n'a pas activé le mode nuit dans les paramètres.
        Application.Current.UserAppTheme = ModeSombre ? AppTheme.Dark : AppTheme.Light;
    }

    // Ouvre les réglages Android de l'application.
    // Utile si le joueur a refusé la permission : seul le téléphone peut la redonner.
    // [RelayCommand] génère la commande OuvrirReglagesTelephoneCommand pour le bouton.
    [RelayCommand]
    private void OuvrirReglagesTelephone()
    {
        AppInfo.Current.ShowSettingsUI();
    }

    private async Task DemanderPermissionAsync()
    {
        try
        {
            await LocalNotificationCenter.Current.RequestNotificationPermission();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Permission notifications : " + ex.Message);
        }
    }
}


/* =====================================================================
   EXTRAITS À COPIER DANS VOS AUTRES FICHIERS (ce commentaire est ignoré
   par le compilateur, vous pouvez le supprimer une fois les 3 étapes faites)
   =====================================================================

   --- 1) ServiceNotificationsApi.cs : REMPLACER AfficherNotificationAsync ---
   (ajoutez "using Beat_Legend.VuesModeles;" en haut du fichier)

   public async Task AfficherNotificationAsync(int id, string titre, string description)
   {
       // Le joueur a coupé les notifications dans les paramètres : on n'affiche rien.
       // (La cloche continue de se remplir grâce au stock.)
       if (!ParametresVueModeles.Instance.NotificationsActives)
       {
           return;
       }

       await LocalNotificationCenter.Current.Show(new NotificationRequest
       {
           NotificationId = id,
           Title = titre,
           Description = description,

           // Mode silencieux : la notification s'affiche sans son.
           // Si Visual Studio ne reconnaît pas "Silent", mettez à jour le package
           // Plugin.LocalNotification dans NuGet.
           Silent = ParametresVueModeles.Instance.ModeSilencieux
       });
   }

   --- 2) App.xaml.cs : appliquer le thème dès le démarrage ---
   (dans le constructeur, juste après InitializeComponent())

   ParametresVueModeles.Instance.AppliquerTheme();

   --- 3) AppShell.xaml : ajouter la page au menu latéral ---
   (copiez le modèle d'une de vos pages existantes)

   <ShellContent Title="Paramètres"
                 ContentTemplate="{DataTemplate vues:ParametresPage}"
                 Route="ParametresPage" />

   --- À SAVOIR : le mode nuit et vos pages existantes ---
   Vos pages écrivent les couleurs en dur (BackgroundColor="White", TextColor="Black").
   Elles resteront blanches en mode nuit. Remplacez-les, page par page, par :
       BackgroundColor="{AppThemeBinding Light=White, Dark=#121212}"
       TextColor="{AppThemeBinding Light=Black, Dark=White}"
   ===================================================================== */