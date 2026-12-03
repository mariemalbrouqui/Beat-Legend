using System.Net.Http.Headers;
using System.Net.Http.Json;
using Plugin.Firebase.CloudMessaging;

namespace Beat_Legend.Services;

public sealed class ServiceNotifications
{
    public static ServiceNotifications Instance { get; } = new();

    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://VOTRE-API-NOTIFS/")
    };

    // Ajoute le JWT du joueur dans la requête
    private async Task AjouterJwtAsync()
    {
        var jwt = await SecureStorage.Default.GetAsync("token");
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", jwt);
    }

    public async Task EnregistrerAsync()
    {
        try
        {
            // 1. Demander l'autorisation d'afficher des notifications
            var statut = await Permissions.RequestAsync<Permissions.PostNotifications>();
            if (statut != PermissionStatus.Granted) return;

            // 2. Récupérer le jeton Firebase de ce téléphone
            var jeton = await CrossFirebaseCloudMessaging.Current.GetTokenAsync();

            // 3. L'envoyer à notre API
            await AjouterJwtAsync();
            await _http.PostAsJsonAsync("devices",
                new AppareilDto(jeton, DeviceInfo.Platform.ToString()));
        }
        catch (Exception)
        {
            // Une erreur de notification ne doit pas bloquer la connexion
        }
    }

    public async Task DesenregistrerAsync()
    {
        try
        {
            var jeton = await CrossFirebaseCloudMessaging.Current.GetTokenAsync();
            await AjouterJwtAsync();
            await _http.DeleteAsync($"devices/{Uri.EscapeDataString(jeton)}");
        }
        catch (Exception)
        {
        }
    }
}