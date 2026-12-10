namespace Beat_Legend.Core.Modeles;
// Représente UNE notification telle que l'API la renvoie (route GET /notifications).
// C'est un "DTO" (Data Transfer Object) : une classe qui sert uniquement à transporter des données.
// Chaque propriété correspond à un champ du JSON envoyé par l'API.
public class NotificationDto
{
    // Identifiant unique de la notification.
    // Guid = type d'identifiant long et unique (un UUID), généré par l'API.
    // On s'en sert pour ne pas afficher deux fois la même notification
    // et pour la marquer comme lue (PATCH /notifications/{id}/read).
    public Guid Id { get; set; }

    // Titre de la notification (affiché en gras sur le téléphone)
    public string Title { get; set; } = string.Empty;

    // Texte détaillé de la notification
    public string Message  { get; set; } = string.Empty;

    // true = le joueur l'a déjà lue, false = elle est nouvelle.
    // Le service n'affiche que les notifications dont IsRead vaut false.
    public bool IsRead { get; set; }

    // Catégorie de la notification : nouveau booster, cadeau, vente, achat,
    // exécution d'un ordre automatique...
    // La cloche s'en sert pour ranger la notification dans le bon onglet
    // (Notifications, Cadeaux ou Marché).
    public string Type { get; set; } = string.Empty;

    // Date et heure de création de la notification
    public DateTime CreatedAt { get; set; }
}