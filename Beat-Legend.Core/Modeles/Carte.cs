using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Beat_Legend.Core.Modeles
{
    public class Carte : INotifyPropertyChanged
    {
        #region Attributs
        string id;
        string rarete;
        string imageUrl;
        Quote quote;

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
        public string Rarete
        {
            get { return rarete; }
            set { rarete = value; }
        }

        [JsonPropertyName("imageUrl")]
        public string ImageUrl
        {
            get { return imageUrl; }
            set { imageUrl = value; }
        }

        [JsonPropertyName("quote")]
        public Quote Quote
        {
            get { return quote; }
            set { quote = value; }
        }

        [JsonIgnore]
        public string? PositionId { get; set; }

        #endregion
    }
}