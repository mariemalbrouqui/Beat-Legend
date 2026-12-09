// ===================== IMPORTATIONS (using) =====================
// Chaque "using" donne accès à des classes dont on a besoin dans ce fichier.

using Beat_Legend.Modeles;               // Nos classes de données (Carte, Profil, Annonce, ReponseCartes...)
using Beat_Legend.Core.Modeles;          // Nos classes de données (Carte, Profil, Annonce, ReponseCartes...)
using System.Net;                        // Pour HttpStatusCode (par exemple 401 Unauthorized)
using System.Net.Http.Headers;           // Pour ajouter le jeton (JWT) dans les requêtes
using System.Net.Http.Json;               // Pour envoyer / lire du JSON facilement
using Microsoft.Maui.Storage;            // Pour SecureStorage (stockage sécurisé du jeton)
using System.Text.Json;

namespace Beat_Legend.Services;

// ===================== DTO (objets de transfert de données) =====================
// Un "record" est une classe très courte, faite pour transporter des données.
// Les noms des propriétés correspondent aux champs du JSON renvoyé par l'API.
// Le "?" après un type (string?) signifie que la valeur peut être vide (null).

// Informations du joueur connecté
public record UserDto(Guid Id, string Username, string? DisplayName, decimal Balance);

// Réponse de l'API à la connexion (route auth/login) ou au renouvellement (auth/refresh)
public record TokenResponse(string AccessToken,     // Jeton d'accès : à envoyer à chaque requête
    string? RefreshToken,                            // Jeton de renouvellement : sert à en obtenir un nouveau
    int ExpiresIn,                                   // Durée de validité du jeton d'accès (en secondes)
    UserDto? User);                                  // Les infos du joueur

// Une carte possédée par le joueur dans son portefeuille
public record PositionDto(
    string Id,                  // Identifiant de la position
    string State,               // État ("owned" = possédée)
    decimal AcquisitionCost,    // Prix auquel la carte a été achetée
    Carte Card,                 // La carte elle-même
    decimal CurrentValue,       // Valeur actuelle
    decimal Performance);       // Gain ou perte

// Réponse de la route portfolio : tout le portefeuille du joueur
public record PortfolioResponse(
    decimal Balance,                 // Argent disponible
    string? Currency,                // Devise
    List<PositionDto> Positions,     // Les cartes possédées
    decimal AcquisitionCost,         // Total investi
    decimal CurrentValue,            // Valeur totale actuelle
    decimal Performance);            // Gain ou perte total

// Une offre de vente sur le marché
public record OffreDto(string Id, decimal Price, string Status, string CopyId, string CardId, string Seller);

// Réponse de la route cards/{id}/offers : la liste des offres pour une carte
public record OffresReponse(string CardId, List<OffreDto> Items);

public record RecuAchat(string? Id, string? Status);

// Les réponses de réservation, d'ordre conditionnel et de transaction ne sont
// pas décrites dans le fichier OpenAPI : JsonElement permet de conserver leur JSON
// sans inventer des propriétés que le serveur ne garantit pas.
public record ResultatReservation(JsonElement? Donnees, string? Erreur)
{
    public bool Succes => Erreur == null;
}


// ===================== LE SERVICE =====================
// Cette classe regroupe TOUS les appels à l'API : connexion, cartes, portefeuille, ventes...
// "sealed" : on ne peut pas créer de classe qui en hérite.
public sealed class ServiceApi
{
    // ===================== SINGLETON =====================
    // Une seule instance pour toute l'application :
    // ServiceApi.Instance.SeConnecterAsync(...)
    // Ainsi le jeton, le cache et le HttpClient sont partagés partout.
    public static ServiceApi Instance { get; } = new();

    // ===================== ATTRIBUTS =====================

    // Objet qui envoie les requêtes HTTP à l'API.
    // BaseAddress : toutes les routes s'ajoutent à cette adresse
    // (exemple : "cards" devient https://api-cartes-g1.fldsio.com/cards).

    public ServiceApi(HttpClient? http = null)
    {
        if (http != null) _http = http;
    }
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api-cartes-g1.fldsio.com/")
    };

    // Identifiant saisi à la connexion (sert à reconnaître nos annonces)
    private string _username = "";

    // --- Cache des cartes : évite de retélécharger tout le catalogue à chaque écran ---
    private List<Carte>? _cacheCartes;                          // Les cartes gardées en mémoire
    private DateTime _cacheDate;                                // Date du dernier téléchargement
    private Task<List<Carte>?>? _chargementEnCours;             // Téléchargement en cours (pour le partager)
    private bool _cacheEstPerime;
    private static readonly TimeSpan DureeCache = TimeSpan.FromMinutes(10);   // Durée de validité du cache

    // Informations utilisées par l'interface pour signaler les données anciennes.
    public bool CartesPerimees =>
        _cacheCartes != null && (_cacheEstPerime || DateTime.UtcNow - _cacheDate >= DureeCache);

    public DateTime? DerniereMajCartesUtc =>
        _cacheCartes == null ? null : _cacheDate;

    #region Authentification

    // Connexion (nom court). Elle appelle simplement SeConnecterAsync.
    public async Task<bool> LoginAsync(string username, string password)
    {
        return await SeConnecterAsync(username, password);
    }


    // Connexion du joueur. Renvoie true si ça a marché, false sinon.
    public async Task<bool> SeConnecterAsync(string username, string password)
    {
        // 1. Envoyer l'identifiant et le mot de passe à l'API (POST auth/login).
        //    "new { username, password }" crée un objet anonyme transformé en JSON.
        var response = await _http.PostAsJsonAsync("auth/login", new { username, password });

        // 2. Mémoriser l'identifiant saisi
        _username = username;

        // 3. Si l'API refuse (mauvais identifiant ou mot de passe), on s'arrête.
        //    Remarque : ici on ne sait pas POURQUOI ça a échoué, on pourrait lire
        //    response.StatusCode pour distinguer les cas.
        if (!response.IsSuccessStatusCode)
            return false;

        // 4. Transformer le JSON reçu en objet TokenResponse
        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();

        // 5. Enregistrer les jetons (dans SecureStorage et dans le HttpClient)
        if (!await SauverJetonsAsync(result))
            return false;

        // 6. Sans infos du joueur, on ne peut pas continuer
        if (result!.User == null)
            return false;

        // 7. Créer le profil du joueur connecté et le garder en mémoire
        //    (DisplayName s'il existe, sinon l'identifiant)
        Profil.Definir(new Profil(
            result.User.Id,
            result.User.DisplayName ?? result.User.Username,
            result.User.Balance,
            result.AccessToken));

        // 8. Charger les cartes du joueur. Si ça échoue, la connexion reste valable :
        //    on note juste l'erreur dans la fenêtre Sortie.
        try { await ChargerCollectionAsync(); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Collection KO : " + ex.Message); }



        // 9. Démarrer les notifications. Une erreur ici ne doit pas faire échouer la connexion.
        try
        {
            await ServiceNotificationsApi.Instance.DemarrerNotifications();
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Notifications KO : " + ex.Message); }

        return true;
    }



    // Création d'un compte.
    // Renvoie null si tout s'est bien passé, sinon le message d'erreur de l'API.
    public async Task<string?> InscrireAsync(string username, string password, string displayName)
    {
        var response = await _http.PostAsJsonAsync("auth/register", new { username, password, displayName });

        if (response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadAsStringAsync();
    }

    // Demande un nouveau jeton d'accès grâce au jeton de renouvellement.
    // Utile quand le jeton d'accès a expiré (code 401).
    public async Task<bool> RefreshAsync()
    {
        // 1. Lire le jeton de renouvellement enregistré
        var refreshToken = await SecureStorage.Default.GetAsync("refresh_token");
        if (string.IsNullOrEmpty(refreshToken)) return false;

        // 2. Le présenter à l'API (POST auth/refresh)
        var response = await _http.PostAsJsonAsync("auth/refresh", new { refreshToken });
        if (!response.IsSuccessStatusCode) return false;

        // 3. Enregistrer les nouveaux jetons
        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();
        return await SauverJetonsAsync(result);
    }


    // Déconnexion : on oublie les jetons.
    // Remarque : le profil en mémoire (Profil.Actuel) n'est pas vidé ici.
    public Task SeDeconnecterAsync()

    {
        // Retirer le jeton des requêtes suivantes
        _http.DefaultRequestHeaders.Authorization = null;

        // Supprimer les jetons enregistrés
        SecureStorage.Default.Remove("token");
        SecureStorage.Default.Remove("refresh_token");
        ServiceNotificationsApi.Instance.ArreterNotifications();



        // La méthode n'attend rien : on renvoie une tâche déjà terminée
        return Task.CompletedTask;
    }

    // Enregistre les jetons reçus. Renvoie false s'il n'y a pas de jeton d'accès.
    private async Task<bool> SauverJetonsAsync(TokenResponse? result)
    {
        if (string.IsNullOrEmpty(result?.AccessToken))
            return false;

        // Jeton d'accès enregistré sous la clé "token"
        // (c'est la même clé que lit le service de notifications)
        await SecureStorage.Default.SetAsync("token", result.AccessToken);

        // Jeton de renouvellement, s'il existe
        if (!string.IsNullOrEmpty(result.RefreshToken))
            await SecureStorage.Default.SetAsync("refresh_token", result.RefreshToken);

        // Ajouter le jeton à TOUTES les prochaines requêtes du HttpClient
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", result.AccessToken);
        return true;
    }

    
    
        // Pas de jeton d'accès = échec
        

    #endregion

    #region Appels protégés

    // Méthode utilisée pour TOUS les appels qui exigent un joueur connecté.
    // Règle : si l'API répond 401 (jeton expiré) -> un seul renouvellement du jeton
    // -> on renvoie la requête -> si ça échoue encore : déconnexion + exception.
    // Le ViewModel qui appelle attrape UnauthorizedAccessException et redirige vers la connexion.
    //
    // "Func<Task<HttpResponseMessage>> envoyer" : on reçoit en paramètre une petite fonction
    // qui envoie la requête. Ainsi on peut la relancer une 2e fois après le renouvellement.
    private async Task<HttpResponseMessage> EnvoyerAvecRenouvellementAsync(
        Func<Task<HttpResponseMessage>> envoyer)
    {
        // 1. Premier essai
        var response = await envoyer();

        // 2. Si ce n'est pas un 401, tout va bien : on renvoie la réponse
        if (response.StatusCode != HttpStatusCode.Unauthorized)
            return response;

        // 3. Une seule tentative de renouvellement, pas de boucle
        if (await RefreshAsync())
            response = await envoyer();   // On renvoie la même requête avec le nouveau jeton

        // 4. Toujours 401 : la session est vraiment expirée
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            // Déconnexion
            await ServiceApi.Instance.SeDeconnecterAsync();

            // On prévient le code appelant par une exception
            throw new UnauthorizedAccessException("Session expirée.");
        }

        return response;
    }

    // Récupère le JSON brut de la route cards (utile pour tester)
    public async Task<string> GetDonneesAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(() => _http.GetAsync("cards"));
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    // Récupère la liste des cartes depuis l'API.
    // forcer = true : on ignore le cache et on retélécharge.
    public Task<List<Carte>?> GetCartesAsync(bool forcer = false)
    {
        // Un cache récent est directement réutilisé.
        if (!forcer && _cacheCartes != null && DateTime.UtcNow - _cacheDate < DureeCache)
        {
            _cacheEstPerime = false;
            return Task.FromResult<List<Carte>?>(_cacheCartes);
        }

        // Si un cache existe mais a dépassé 10 minutes, on le marque comme périmé
        // pendant la tentative d'actualisation.
        if (_cacheCartes != null)
            _cacheEstPerime = true;

        // Un seul téléchargement à la fois.
        _chargementEnCours ??= ChargerEtMettreEnCacheAsync();
        return _chargementEnCours;
    }

    // Télécharge les cartes puis les garde dans le cache.
    // Si le réseau échoue, l'ancien cache est conservé et signalé comme périmé.
    private async Task<List<Carte>?> ChargerEtMettreEnCacheAsync()
    {
        try
        {
            var cartes = await TelechargerCartesAsync();
            _cacheCartes = cartes;
            _cacheDate = DateTime.UtcNow;
            _cacheEstPerime = false;
            return cartes;
        }
        catch (Exception ex) when (_cacheCartes != null &&
            (ex is HttpRequestException || ex is TaskCanceledException))
        {
            System.Diagnostics.Debug.WriteLine(
                "Actualisation du catalogue impossible, utilisation du cache périmé : " + ex.Message);
            _cacheEstPerime = true;
            return _cacheCartes;
        }
        finally
        {
            _chargementEnCours = null;
        }
    }

    // Télécharge TOUTES les cartes. L'API les envoie par pages de 100 :
    // on récupère la page 1, puis les suivantes (4 pages à la fois) jusqu'à la fin.
    private async Task<List<Carte>> TelechargerCartesAsync()
    {
        const int taillePage = 100;   // Nombre de cartes demandées par page
        const int parallele = 4;      // Nombre de pages téléchargées en même temps

        // Fonction locale : télécharge UNE page et renvoie ses cartes
        async Task<List<Carte>> Page(int numero)
        {
            var r = await EnvoyerAvecRenouvellementAsync(
                () => _http.GetAsync($"cards?page={numero}&pageSize={taillePage}"));

            if (!r.IsSuccessStatusCode)
            {
                // Erreur sur la page 1 : c'est grave, on lève une exception
                if (numero == 1) r.EnsureSuccessStatusCode();
                return new();   // Page au-delà de la fin : liste vide
            }

            var rep = await r.Content.ReadFromJsonAsync<ReponseCartes>();
            return rep?.Items ?? new();   // Si rien reçu : liste vide
        }

        var toutes = new List<Carte>();   // Contiendra toutes les cartes

        // Page 1
        var premiere = await Page(1);
        toutes.AddRange(premiere);

        int taille = premiere.Count;   // Taille de page réellement appliquée par l'API
        if (taille == 0) return toutes;

        int prochaine = 2;     // Prochaine page à télécharger
        bool fini = false;

        // Sécurité : on s'arrête de toute façon avant la page 60
        while (!fini && prochaine < 60)
        {
            // Télécharger 4 pages en même temps (Task.WhenAll attend qu'elles soient toutes terminées)
            var pages = await Task.WhenAll(
                Enumerable.Range(prochaine, parallele).Select(Page));

            foreach (var items in pages)
            {
                // Page vide, ou l'API ignore "page" et renvoie encore la première : on s'arrête
                if (items.Count == 0 || toutes.Any(c => c.Id == items[0].Id))
                {
                    fini = true;
                    break;
                }

                toutes.AddRange(items);

                // Page incomplète = c'était la dernière
                if (items.Count < taille)
                {
                    fini = true;
                    break;
                }
            }

            prochaine += parallele;   // Passer aux 4 pages suivantes
        }

        return toutes;
    }

    // Renvoie la carte qui a le prix le plus élevé
    public async Task<Carte> GetCartePlusChereAsync()
    {
        List<Carte> cartes = await GetCartesAsync();

        Carte cartePlusChere = null;

        // Parcours classique pour trouver le maximum
        foreach (Carte carte in cartes)
        {
            // Une carte sans cote n'a pas de prix : on l'ignore
            if (carte.Quote == null)
                continue;

            // Première carte trouvée, ou carte plus chère que la meilleure actuelle
            if (cartePlusChere == null ||
                carte.Quote.Prix > cartePlusChere.Quote.Prix)
            {
                cartePlusChere = carte;
            }
        }

        return cartePlusChere;
    }

    // Récupère le portefeuille en JSON brut (utile pour déboguer)
    public async Task<string> GetPortfolioBrutAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.GetAsync("portfolio"));
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        // Affichage dans la fenêtre Sortie de Visual Studio
        System.Diagnostics.Debug.WriteLine("=== PORTFOLIO === " + json);
        return json;
    }

    // Récupère le portefeuille sous forme d'objet PortfolioResponse
    public async Task<PortfolioResponse?> GetPortfolioAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.GetAsync("portfolio"));
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<PortfolioResponse>();
    }

    // Remplit la collection de cartes du joueur connecté (Profil.Actuel.CollCartes)
    public async Task ChargerCollectionAsync()
    {
        // 1. Récupérer le portefeuille
        var portfolio = await GetPortfolioAsync();

        // Rien à faire s'il n'y a pas de portefeuille ou de joueur connecté
        if (portfolio == null || Profil.Actuel == null) return;

        // 2. Mettre à jour l'argent du joueur
        Profil.Actuel.Argent = portfolio.Balance;

        // 3. Récupérer le catalogue complet (pour avoir toutes les infos des cartes)
        var catalogue = await GetCartesAsync() ?? new();

        // 4. Vider l'ancienne collection avant de la reconstruire
        Profil.Actuel.CollCartes.Clear();

        // 5. Parcourir chaque position du portefeuille
        foreach (var position in portfolio.Positions)
        {
            // On ne garde que les cartes possédées ("owned")
            if (position.State != "owned") continue;

            // Chercher la carte dans le catalogue ; sinon utiliser celle de la position
            var modele = catalogue.FirstOrDefault(c => c.Id == position.Card.Id) ?? position.Card;

            // Une copie par position, pour pouvoir porter l'identifiant de position
            // (si on possède 2 fois la même carte, on a 2 objets distincts)
            var carte = new Carte
            {
                Id = modele.Id,
                Nom = modele.Nom,
                Nationalite = modele.Nationalite,
                Style = modele.Style,
                Rarete = modele.Rarete,
                ImageUrl = modele.ImageUrl,
                Quote = modele.Quote,
                PositionId = position.Id
            };

            Profil.Actuel.CollCartes.Add(carte);

        }
    }

    // Achète une carte.
    // null = succès, sinon le message d'erreur renvoyé par l'API
    // Offres actives d'une carte (sans les miennes), de la moins chère à la plus chère
    public async Task<List<OffreDto>> GetOffresAsync(string cardId)
    {
        var r = await EnvoyerAvecRenouvellementAsync(
            () => _http.GetAsync($"cards/{cardId}/offers"));
        r.EnsureSuccessStatusCode();

        var reponse = await r.Content.ReadFromJsonAsync<OffresReponse>();

        return reponse?.Items?
            .Where(o => o.Status == "active"
                && !string.Equals(o.Seller, _username, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(o.Seller, Profil.Actuel?.Nom, StringComparison.OrdinalIgnoreCase))
            .OrderBy(o => o.Price)
            .ToList() ?? new();
    }

    // null = succès, sinon message d'erreur
    public async Task<string?> AcheterOffreAsync(string offerId)
    {
        // Même joueur + même offre = même clé tant que le résultat est incertain
        var nom = $"achat_{_username}_{offerId}";
        var cle = Preferences.Default.Get(nom, "");
        if (cle == "")
        {
            cle = Guid.NewGuid().ToString();
            Preferences.Default.Set(nom, cle);
        }

        try
        {
            // Une requête neuve à chaque envoi (y compris après un 401), avec la même clé
            var response = await EnvoyerAvecRenouvellementAsync(() =>
            {
                // À VÉRIFIER dans Swagger : route et corps
                var requete = new HttpRequestMessage(HttpMethod.Post, "orders/buy")
                {
                    Content = JsonContent.Create(new { offerId })
                };
                requete.Headers.Add("Idempotency-Key", cle);
                return _http.SendAsync(requete);
            });

            var code = (int)response.StatusCode;
            var corps = await response.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine($"=== RECU === {code} : {corps}");

            if (!response.IsSuccessStatusCode)
            {
                bool incertain = code >= 500 || code is 408 or 409 or 425 or 429;
                if (!incertain) Preferences.Default.Remove(nom);
                return string.IsNullOrWhiteSpace(corps) ? $"Achat impossible ({code})." : corps;
            }

            // Reçu invalide : pas de succès, et on GARDE la clé
            if (!RecuValide(corps))
                return "Achat non confirmé. Vérifiez votre collection ou réessayez.";

            Preferences.Default.Remove(nom);
            return null;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return "Connexion interrompue. Vérifiez votre collection avant de réessayer.";
        }
    }

    // Met une carte en vente à un prix donné.
    // null = succès, sinon le message d'erreur
    public async Task<string?> MettreEnVenteAsync(string copyId, decimal prix)
    {
        // POST offers avec l'identifiant de l'exemplaire et le prix demandé
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.PostAsJsonAsync("offers", new { copyId, price = prix }));

        if (response.IsSuccessStatusCode)
        {
            // Affichage de l'offre créée dans la fenêtre Sortie (pour vérifier)
            var corps = await response.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine("=== OFFRE CREEE === " + corps);
            return null;
        }

        // Échec : afficher le code et le message dans la fenêtre Sortie
        var erreur = await response.Content.ReadAsStringAsync();
        System.Diagnostics.Debug.WriteLine($"POST /offers -> {(int)response.StatusCode} : {erreur}");
        return string.IsNullOrWhiteSpace(erreur)
            ? $"Mise en vente impossible ({(int)response.StatusCode})."
            : erreur;
    }

    // Récupère les annonces (offres de vente) du joueur connecté.
    // Remarque : l'API n'a pas de route « mes annonces », donc on interroge les offres
    // de CHAQUE carte du catalogue et on garde celles dont le vendeur est le joueur.
    // Cela fait beaucoup de requêtes : c'est lent si le catalogue est grand.
    public async Task<List<Annonce>> GetMesAnnoncesAsync()
    {
        var resultat = new List<Annonce>();
        var catalogue = await GetCartesAsync() ?? new();

        // Pour chaque carte du catalogue...
        foreach (var carte in catalogue)
        {
            // ...demander ses offres (GET cards/{id}/offers)
            var r = await EnvoyerAvecRenouvellementAsync(
                () => _http.GetAsync($"cards/{carte.Id}/offers"));

            // Erreur sur cette carte : on passe à la suivante
            if (!r.IsSuccessStatusCode) continue;

            var reponse = await r.Content.ReadFromJsonAsync<OffresReponse>();
            if (reponse?.Items == null) continue;

            // ...et parcourir chaque offre
            foreach (var o in reponse.Items)
            {
                // Affichage de contrôle dans la fenêtre Sortie
                System.Diagnostics.Debug.WriteLine($"Offre de '{o.Seller}' (moi : '{_username}' / '{Profil.Actuel?.Nom}')");

                // Le vendeur est-il moi ? On compare avec l'identifiant saisi et avec le nom affiché,
                // sans tenir compte des majuscules.
                bool estMoi = string.Equals(o.Seller, _username, StringComparison.OrdinalIgnoreCase)
                           || string.Equals(o.Seller, Profil.Actuel?.Nom, StringComparison.OrdinalIgnoreCase);

                // On garde l'offre si elle est active ET si elle est à moi
                if (o.Status == "active" && estMoi)
                {
                    resultat.Add(new Annonce
                    {
                        OffreId = o.Id,
                        Prix = o.Price,
                        Carte = carte
                    });
                }
            }
        }

        return resultat;
    }

    // Annule une annonce (supprime l'offre de vente).
    // null = succès, sinon le message d'erreur de l'API
    public async Task<string?> AnnulerAnnonceAsync(string offerId)
    {
        // DELETE offers/{id}
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.DeleteAsync($"offers/{offerId}"));

        if (response.IsSuccessStatusCode)
            return null;

        // Échec : afficher le détail dans la fenêtre Sortie
        var erreur = await response.Content.ReadAsStringAsync();
        System.Diagnostics.Debug.WriteLine($"DELETE /offers/{offerId} -> {(int)response.StatusCode} : {erreur}");
        return string.IsNullOrWhiteSpace(erreur)
            ? $"Annulation impossible ({(int)response.StatusCode})."
            : erreur;
    }
    // Réserve une offre pendant un nombre de minutes donné (5 minutes par défaut).
    // L'API OpenAPI confirme POST /offers/{id}/reservations.
    // Les champs de la réponse n'étant pas documentés, on renvoie le JSON brut analysé.
    public async Task<ResultatReservation> ReserverOffreAsync(
        string offerId, int durationMinutes = 5)
    {
        if (string.IsNullOrWhiteSpace(offerId))
            return new ResultatReservation(null, "Identifiant d'offre manquant.");

        if (durationMinutes <= 0)
            return new ResultatReservation(null, "La durée de réservation doit être positive.");

        var response = await EnvoyerAvecRenouvellementAsync(() =>
            _http.PostAsJsonAsync(
                $"offers/{offerId}/reservations",
                new { durationMinutes }));

        var corps = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            return new ResultatReservation(null, ErreurApi(response, corps, "Réservation impossible"));

        return new ResultatReservation(AnalyserJsonOptionnel(corps), null);
    }

    // Annule une réservation existante : DELETE /reservations/{id}.
    public async Task<string?> AnnulerReservationAsync(string reservationId)
    {
        if (string.IsNullOrWhiteSpace(reservationId))
            return "Identifiant de réservation manquant.";

        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.DeleteAsync($"reservations/{reservationId}"));

        if (response.IsSuccessStatusCode)
            return null;

        var corps = await response.Content.ReadAsStringAsync();
        return ErreurApi(response, corps, "Annulation de réservation impossible");
    }

    // Liste les ordres conditionnels enregistrés côté serveur.
    // La réponse n'étant pas typée dans OpenAPI, elle est conservée en JsonElement.
    public async Task<JsonElement?> GetOrdresConditionnelsAsync()
    {
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.GetAsync("conditional-orders"));
        response.EnsureSuccessStatusCode();

        var corps = await response.Content.ReadAsStringAsync();
        return AnalyserJsonOptionnel(corps);
    }

    // Crée un ordre conditionnel côté serveur.
    // "type" est transmis tel que défini par le serveur (ex. type d'ordre attendu par l'API).
    public async Task<ResultatReservation> CreerOrdreConditionnelAsync(
        string type,
        string cardId,
        string? copyId,
        decimal threshold,
        int quantity = 1,
        DateTimeOffset? expiresAt = null)
    {
        if (string.IsNullOrWhiteSpace(type))
            return new ResultatReservation(null, "Type d'ordre manquant.");
        if (string.IsNullOrWhiteSpace(cardId))
            return new ResultatReservation(null, "Identifiant de carte manquant.");
        if (threshold <= 0)
            return new ResultatReservation(null, "Le seuil doit être supérieur à zéro.");
        if (quantity <= 0)
            return new ResultatReservation(null, "La quantité doit être supérieure à zéro.");

        var corpsDemande = new
        {
            type,
            cardId,
            copyId,
            threshold,
            quantity,
            expiresAt
        };

        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.PostAsJsonAsync("conditional-orders", corpsDemande));

        var corps = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            return new ResultatReservation(null, ErreurApi(response, corps, "Création de l'ordre impossible"));

        return new ResultatReservation(AnalyserJsonOptionnel(corps), null);
    }

    // Modifie le seuil et/ou l'expiration d'un ordre existant.
    // OpenAPI exige les deux propriétés, même si leur valeur peut être null.
    public async Task<string?> ModifierOrdreConditionnelAsync(
        string orderId,
        decimal? threshold,
        DateTimeOffset? expiresAt)
    {
        if (string.IsNullOrWhiteSpace(orderId))
            return "Identifiant d'ordre manquant.";

        var response = await EnvoyerAvecRenouvellementAsync(() =>
            _http.PatchAsJsonAsync(
                $"conditional-orders/{orderId}",
                new { threshold, expiresAt }));

        if (response.IsSuccessStatusCode)
            return null;

        var corps = await response.Content.ReadAsStringAsync();
        return ErreurApi(response, corps, "Modification de l'ordre impossible");
    }

    // Supprime un ordre conditionnel : DELETE /conditional-orders/{id}.
    public async Task<string?> SupprimerOrdreConditionnelAsync(string orderId)
    {
        if (string.IsNullOrWhiteSpace(orderId))
            return "Identifiant d'ordre manquant.";

        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.DeleteAsync($"conditional-orders/{orderId}"));

        if (response.IsSuccessStatusCode)
            return null;

        var corps = await response.Content.ReadAsStringAsync();
        return ErreurApi(response, corps, "Suppression de l'ordre impossible");
    }

    // Historique d'activité financière : GET /transactions?page=...&pageSize=...
    public async Task<JsonElement?> GetTransactionsAsync(int page = 1, int pageSize = 20)
    {
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page));
        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.GetAsync($"transactions?page={page}&pageSize={pageSize}"));
        response.EnsureSuccessStatusCode();

        var corps = await response.Content.ReadAsStringAsync();
        return AnalyserJsonOptionnel(corps);
    }

    private static JsonElement? AnalyserJsonOptionnel(string corps)
    {
        if (string.IsNullOrWhiteSpace(corps))
            return null;

        using var document = JsonDocument.Parse(corps);
        return document.RootElement.Clone();
    }

    private static string ErreurApi(
        HttpResponseMessage response, string corps, string operation)
    {
        return string.IsNullOrWhiteSpace(corps)
            ? $"{operation} ({(int)response.StatusCode})."
            : corps;
    }

    public async Task<string?> OffrirCarteAsync(string copyId, string destinataire)
    {
        // Envoi de la requête. EnvoyerAvecRenouvellementAsync s'occupe du jeton expiré (401),
        // ce que ne ferait pas un service séparé avec son propre HttpClient.
        // L'expéditeur n'est pas dans le corps : l'API le déduit du jeton du joueur connecté.
        var response = await EnvoyerAvecRenouvellementAsync(
            () => _http.PostAsJsonAsync("gifts", new { copyId, recipientUsername = destinataire }));

        // Succès : rafraîchir le portefeuille pour que la carte donnée disparaisse
        // immédiatement de la collection de l'expéditeur.
        if (response.IsSuccessStatusCode)
        {
            try
            {
                await ChargerCollectionAsync();
            }
            catch (Exception ex)
            {
                // Le don est déjà accepté côté serveur : une erreur de rafraîchissement
                // ne doit pas faire croire que le don a échoué.
                System.Diagnostics.Debug.WriteLine("Don effectué, mais portefeuille non actualisé : " + ex.Message);
            }

            return null;
        }

        // Échec : afficher le détail dans la fenêtre Sortie pour comprendre
        var erreur = await response.Content.ReadAsStringAsync();
        System.Diagnostics.Debug.WriteLine($"POST /gifts -> {(int)response.StatusCode} : {erreur}");

        return string.IsNullOrWhiteSpace(erreur)
            ? $"Envoi impossible ({(int)response.StatusCode})."
            : erreur;
    }

    private static bool RecuValide(string corps)
    {
        try
        {
            var recu = JsonSerializer.Deserialize<RecuAchat>(
                corps, new JsonSerializerOptions(JsonSerializerDefaults.Web));

            // L'API confirme l'achat avec "succeeded" et ne renvoie pas offerId.
            return recu is not null
                && !string.IsNullOrWhiteSpace(recu.Id)
                && string.Equals(recu.Status, "succeeded",
                    StringComparison.OrdinalIgnoreCase);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    #endregion
}