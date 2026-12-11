// ===================== IMPORTATIONS (using) =====================
// Chaque "using" donne accès à des classes dont on a besoin dans ce fichier.

using Beat_Legend.Modeles;
using Beat_Legend.Core.Modeles;
using Beat_Legend.Core.Services;
using Beat_Legend.VuesModeles;
using Microsoft.Maui.Controls;                   // Pour accéder à Application.Current
using Microsoft.Maui.Dispatching;                // Pour utiliser le minuteur (IDispatcherTimer)
using Microsoft.Maui.Storage;                    // Pour lire le jeton enregistré (SecureStorage)
using Plugin.LocalNotification;                  // Le package qui affiche les notifications sur le téléphone
using Plugin.LocalNotification.Core.Models;      // La classe NotificationRequest (le contenu d'une notification)
using System.Net.Http.Headers;                   // Pour ajouter le jeton (JWT) dans la requête
using System.Net.Http.Json;                      // Pour transformer le JSON de l'API en objets C#

namespace Beat_Legend.Services;

// Cette classe s'occupe de tout ce qui concerne les notifications :
// demander à l'API s'il y en a de nouvelles, puis les afficher sur le téléphone.
public class ServiceNotificationsApi : IServiceNotificationsApi
{
    // ===================== SINGLETON =====================
    // "Instance" permet d'utiliser la même classe partout dans l'application :
    // ServiceNotificationsApi.Instance.DemarrerNotifications();
    // Il n'y a donc qu'un seul minuteur et une seule liste pour toute l'application.
    public static ServiceNotificationsApi Instance { get; } = new();

    // ===================== ATTRIBUTS =====================

    // Objet qui envoie les requêtes à l'API (GET, POST, PATCH...)
    private readonly HttpClient httpClient;

    // Minuteur qui déclenche une vérification toutes les 30 secondes
    // Le "?" signifie qu'il peut être vide (null) tant qu'on ne l'a pas créé.
    private IDispatcherTimer? timer;

    // Liste des identifiants des notifications déjà affichées.
    // Sans elle, la même notification réapparaîtrait toutes les 30 secondes.
    // Guid = type d'identifiant utilisé par l'API (un UUID).
    private readonly List<Guid> dejaAffichees = new();

    // Stock des notifications non lues : c'est lui qui remplit la cloche,
    // même si le joueur a coupé les notifications du téléphone.
    private readonly List<NotificationDto> stock = new();

    // Identifiants qu'on est en train de marquer comme lus (évite qu'un rafraîchissement les remette)
    private readonly HashSet<Guid> marqueesLues = new();

    public IReadOnlyList<NotificationDto> NonLues => stock;

    // Prévient la cloche que le stock a changé
    public event Action? StockChange;

    // ===================== CONSTRUCTEUR =====================
    // Appelé automatiquement à la création de l'objet : il prépare le HttpClient.
    public ServiceNotificationsApi()
    {
        // Adresse de base de l'API : toutes les routes s'ajoutent à cette adresse
        httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://api-cartes-g1.fldsio.com ")
        };
    }

    // ===================== DÉMARRAGE =====================
    // À appeler juste après la connexion du joueur.
    public async Task DemarrerNotificationsAsync()
    {
        // 1. Demande au joueur l'autorisation d'afficher des notifications
        //    (obligatoire sur les téléphones récents)
        await LocalNotificationCenter.Current
            .RequestNotificationPermission();

        // 2. Si un minuteur existait déjà (reconnexion), on l'arrête pour éviter d'en avoir deux
        timer?.Stop();

        // 3. Création d'un nouveau minuteur
        timer = Application.Current.Dispatcher.CreateTimer();

        // 4. Il se déclenchera toutes les 30 secondes
        timer.Interval = TimeSpan.FromSeconds(30);

        // 5. À chaque déclenchement ("Tick"), on lance la vérification des notifications
        timer.Tick += async (s, e) =>
        {
            await VerifierNotificationsAsync();
        };

        // 6. On démarre le minuteur
        timer.Start();

        // 7. Première vérification immédiate, sans attendre les 30 secondes
        await VerifierNotificationsAsync();
    }

    // ===================== AFFICHAGE D'UNE NOTIFICATION =====================
    // Affiche une notification sur le téléphone.
    // "public" : une autre classe peut aussi l'utiliser (par exemple après l'envoi d'un cadeau).
    // Le premier paramètre sert d'identifiant : deux notifications avec le même
    // identifiant se remplacent au lieu de s'empiler.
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
    // ===================== VÉRIFICATION AUPRÈS DE L'API =====================
    // Appelée toutes les 30 secondes : demande à l'API les notifications du joueur
    // et affiche celles qui sont nouvelles.
    // "private" : seule cette classe l'utilise.
    public async Task VerifierNotificationsAsync()
    {
        // try/catch : si un problème arrive (pas de réseau, serveur arrêté...),
        // l'application ne plante pas, on note juste l'erreur.
        try
        {
            // 1. Récupérer le jeton (JWT) enregistré lors de la connexion
            string token = await SecureStorage.Default.GetAsync("token");

            // 2. Pas de jeton = joueur non connecté : on s'arrête là
            if (string.IsNullOrEmpty(token))
            {
                return;
            }

            // 3. Ajouter le jeton dans la requête.
            //    L'API reconnaît ainsi quel joueur demande ses notifications.
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            // 4. Envoyer la requête GET /notifications à l'API
            HttpResponseMessage reponse =
                await httpClient.GetAsync("notifications");

            // 5. Afficher la réponse brute dans la fenêtre "Sortie" de Visual Studio
            //    (utile pour vérifier ce que renvoie l'API). On pourra le supprimer à la fin.
            string json = await reponse.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine("Notifs : " + (int)reponse.StatusCode + " " + json);

            // 6. Si l'API a répondu correctement (code 200)
            if (reponse.IsSuccessStatusCode)
            {
                // 7. Transformer le JSON reçu en liste d'objets NotificationDto
                List<NotificationDto> notifications =
                    await reponse.Content.ReadFromJsonAsync<List<NotificationDto>>();

                // 8. Vérifier que la liste existe
                if (notifications != null)
                {
                    // Mise à jour du stock de la cloche (indépendante de l'affichage sur le téléphone)
                    stock.Clear();
                    stock.AddRange(notifications.Where(n => !n.IsRead && !marqueesLues.Contains(n.Id)));
                    StockChange?.Invoke();

                    // 9. Parcourir chaque notification reçue
                    foreach (NotificationDto notification in notifications)
                    {
                        // On n'affiche que si elle est NON LUE
                        // ET si on ne l'a pas déjà affichée
                        if (!notification.IsRead && !dejaAffichees.Contains(notification.Id))
                        {
                            // Mémoriser qu'elle est affichée AVANT l'affichage :
                            // si une autre vérification démarre pendant l'attente (minuteur + ouverture
                            // de la cloche), elle ne la rejouera pas.
                            dejaAffichees.Add(notification.Id);

                            // Afficher la notification sur le téléphone.
                            // GetHashCode() transforme l'identifiant Guid en nombre entier,
                            // et Math.Abs() évite un nombre négatif.
                            await AfficherNotificationAsync(
                                Math.Abs(notification.Id.GetHashCode()),
                                notification.Title,
                                notification.Message);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // En cas d'erreur : on l'écrit dans la fenêtre Sortie sans faire planter l'application
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }
    public async Task MarquerCommeLueAsync(NotificationDto notification)
    {
        // On la retire tout de suite de la cloche (l'interface réagit instantanément)
        marqueesLues.Add(notification.Id);
        stock.Remove(notification);
        StockChange?.Invoke();

        try
        {
            string token = await SecureStorage.Default.GetAsync("token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("Joueur non connecté");

            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage reponse =
                await httpClient.PatchAsync($"notifications/{notification.Id}/read", null);
            reponse.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            // L'API a refusé : on remet la notification dans la cloche
            System.Diagnostics.Debug.WriteLine(ex.Message);
            marqueesLues.Remove(notification.Id);
            stock.Add(notification);
            StockChange?.Invoke();
        }
    }
  
    // ===================== ARRÊT =====================
    // À appeler quand le joueur se déconnecte.
    public async Task ArreterNotificationsAsync()
    {
        // Arrêter le minuteur (plus de vérification)
        timer?.Stop();

        // Vider la liste pour que le prochain joueur reparte de zéro
        dejaAffichees.Clear();
        stock.Clear(); // Vider la cloche
        marqueesLues.Clear(); // Vider la liste des notifications en cours de marquage comme lues
        StockChange?.Invoke(); // Prévenir la cloche que le stock a changé
    }
}