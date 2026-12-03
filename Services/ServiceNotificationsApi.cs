using Beat_Legend.Modeles;
using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Storage;

namespace Beat_Legend.Services;

public class ServiceNotificationsApi
{
    public static ServiceNotificationsApi Instance { get; } = new();

    private readonly HttpClient httpClient;
    private IDispatcherTimer? timer;

    public ServiceNotificationsApi()
    {
        httpClient = new HttpClient();
        httpClient.BaseAddress =
            new Uri("https://api-cartes-g1.fldsio.com/");
    }

    public async Task DemarrerNotifications()
    {
        await LocalNotificationCenter.Current
            .RequestNotificationPermission();

        // Test de notification temporaires pour vérifier que les notifications fonctionnent (à supprimer plus tard) faire avec un telephone
        LocalNotificationCenter.Current.Show(
            new NotificationRequest
            {
                NotificationId = 1,
                Title = "Test notification",
                Description = "Si vous voyez ceci, les notifications fonctionnent."
            });

        timer?.Stop();
        timer = Application.Current.Dispatcher.CreateTimer();

        timer.Interval = TimeSpan.FromSeconds(30);

        timer.Tick += async (s, e) =>
        {
            await VerifierNotifications();
        };

        timer.Start();

        await VerifierNotifications();
    }

    private async Task VerifierNotifications()
    {
        try
        {
            string token =
                await SecureStorage.Default.GetAsync("token");

            if (string.IsNullOrEmpty(token))
            {
                return;
            }

            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage reponse =
                await httpClient.GetAsync("notifications");

            if (reponse.IsSuccessStatusCode)
            {
                List<NotificationDto> notifications =
                    await reponse.Content
                    .ReadFromJsonAsync<List<NotificationDto>>();

                if (notifications != null)
                {
                    foreach (NotificationDto notification in notifications)
                    {
                        if (!notification.EstLue)
                        {
                            LocalNotificationCenter.Current.Show(
                                new NotificationRequest
                                {
                                    NotificationId = notification.Identifiant,
                                    Title = notification.Titre,
                                    Description = notification.Contenu
                                });

                            await httpClient.PatchAsync(
                                $"notifications/{notification.Identifiant}/read",
                                null);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

    public void ArreterNotifications()
    {
        timer?.Stop();
    }
}
