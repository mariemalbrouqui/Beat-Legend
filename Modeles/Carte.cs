using Beat_Legend.Services;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Beat_Legend.Modeles
{
    public class Carte : INotifyPropertyChanged
    {
        #region Attributs
        string id;
        string rarete;
        string imageUrl;
        Quote quote;

        private ImageSource? image;
        private bool imageDemandee;

        public event PropertyChangedEventHandler? PropertyChanged;
        #endregion

        #region Constructeurs
        public Carte()
        {
        }

        public Carte(string id, string rarete, string imageUrl, Quote quote)
        {
            this.id = id;
            this.rarete = rarete;
            this.imageUrl = imageUrl;
            this.quote = quote;
        }
        #endregion

        #region Getters/Setters
        [JsonPropertyName("id")]
        public string Id
        {
            get { return id; }
            set { id = value; }
        }

        [JsonPropertyName("name")]
        public string Nom { get; set; }

        [JsonPropertyName("nationality")]
        public string Nationalite { get; set; }

        [JsonPropertyName("style")]
        public string Style { get; set; }

        [JsonPropertyName("rarity")]
        public string Rarete { get; set; }

        [JsonPropertyName("imageUrl")]
        public string ImageUrl { get; set; }

        [JsonPropertyName("quote")]
        public Quote Quote
        {
            get { return quote; }
            set { quote = value; }
        }

        [JsonIgnore]
        public string? PositionId { get; set; }


        // Se télécharge au premier affichage, puis prévient l'écran quand elle arrive
        [JsonIgnore]
        public ImageSource? Image
        {
            get
            {
                if (!imageDemandee)
                {
                    imageDemandee = true;
                    _ = ChargerImageAsync();
                }
                return image;
            }
        }

        [JsonIgnore]
        public Color CouleurRarete => Rarete?.ToLower() switch
        {
            "common" => Color.FromArgb("#9E9E9E"),
            "rare" => Color.FromArgb("#3768e6"),
            "epic" => Color.FromArgb("#784bd1"),
            "legendary" => Color.FromArgb("#FFD700"),
            _ => Color.FromArgb("#D9D9D9")
        };
        #endregion

        #region Méthodes
        private async Task ChargerImageAsync()
        {
            var source = await ServiceImages.ObtenirAsync(ImageUrl);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                image = source;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Image)));
            });
        }
        #endregion
    }
}