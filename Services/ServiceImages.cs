using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace Beat_Legend.Services
{
    public static class ServiceImages
    {
        private static readonly HttpClient http = CreerClient();
        private static readonly SemaphoreSlim limite = new(2);   // Wikimedia limite les requêtes simultanées

        private static HttpClient CreerClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            // Wikimedia demande un User-Agent descriptif avec un moyen de contact
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "BeatLegend/1.0 (projet scolaire; contact: ton.email@exemple.fr)");
            return client;
        }

        private static string CheminCache(string url)
        {
            var hash = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(url)));
            return Path.Combine(FileSystem.CacheDirectory, hash + ".img");
        }

        // renvoie null si l'image est introuvable
        public static async Task<ImageSource?> ObtenirAsync(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return null;

            var chemin = CheminCache(url);
            if (File.Exists(chemin))
                return ImageSource.FromStream(() => File.OpenRead(chemin));

            await limite.WaitAsync();
            try
            {
                for (int essai = 0; essai < 3; essai++)
                {
                    using var reponse = await http.GetAsync(url);

                    if (reponse.StatusCode == HttpStatusCode.TooManyRequests)
                    {
                        await Task.Delay(1500 * (essai + 1));   // trop de requêtes : on attend
                        continue;
                    }

                    if (!reponse.IsSuccessStatusCode)
                    {
                        System.Diagnostics.Debug.WriteLine($"Image KO {(int)reponse.StatusCode} : {url}");
                        return null;
                    }

                    var octets = await reponse.Content.ReadAsByteArrayAsync();
                    await File.WriteAllBytesAsync(chemin, octets);
                    return ImageSource.FromStream(() => File.OpenRead(chemin));
                }

                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Image erreur {url} : {ex.Message}");
                return null;
            }
            finally
            {
                limite.Release();
            }
        }
    }
}