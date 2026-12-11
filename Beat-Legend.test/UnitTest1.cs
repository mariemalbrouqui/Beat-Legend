using Beat_Legend.Core.Modeles;
using Beat_Legend.Services;
using Beat_Legend.Tests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Xunit;

namespace Beat_Legend.test
{
    // ---------------------------------------------------------------
    // Tests de la classe Profil
    // ---------------------------------------------------------------
    public class ProfilTests
    {
        [Fact]
        public void Constructeur_Complet_DefinitLesProprietes()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var profil = new Profil(id, "Marie", 150.50m, "token123");

            // Assert
            Assert.Equal(id, profil.Id);
            Assert.Equal("Marie", profil.Nom);
            Assert.Equal(150.50m, profil.Argent);
            Assert.Equal("token123", profil.Token);
        }

        [Fact]
        public void Constructeur_Vide_CollCartesEstInitialisee()
        {
            // Arrange & Act
            var profil = new Profil();

            // Assert : la collection ne doit jamais être null
            Assert.NotNull(profil.CollCartes);
            Assert.Empty(profil.CollCartes);
        }

        [Fact]
        public void PossedeCarte_CarteAbsente_RetourneFaux()
        {
            // Arrange
            var profil = new Profil();
            profil.AjouterCarte(new Carte("c1", "common", "url", new Quote(10m, 1m, "EUR")));

            // Act & Assert
            Assert.False(profil.PossedeCarte("inexistant"));
        }

        [Fact]
        public void PossedeCarte_CartePresente_RetourneVrai()
        {
            // Arrange
            var profil = new Profil();
            profil.AjouterCarte(new Carte("c1", "rare", "url", new Quote(10m, 1m, "EUR")));

            // Act & Assert
            Assert.True(profil.PossedeCarte("c1"));
        }

        [Fact]
        public void AjouterCarte_NouvelleCarte_EstAjouteeUneFois()
        {
            // Arrange
            var profil = new Profil();
            var carte = new Carte("c1", "epic", "url", new Quote(10m, 1m, "EUR"));

            // Act
            profil.AjouterCarte(carte);

            // Assert
            Assert.Single(profil.CollCartes);
            Assert.Same(carte, profil.CollCartes[0]);
        }

        [Fact]
        public void AjouterCarte_Doublon_NEstPasAjouteeDeuxFois()
        {
            // Arrange
            var profil = new Profil();
            var carte = new Carte("c1", "epic", "url", new Quote(10m, 1m, "EUR"));

            // Act
            profil.AjouterCarte(carte);
            profil.AjouterCarte(new Carte("c1", "epic", "url2", new Quote(20m, 2m, "EUR")));

            // Assert : un seul exemplaire, le premier conservé
            Assert.Single(profil.CollCartes);
            Assert.Equal("url", profil.CollCartes[0].ImageUrl);
        }

        [Fact]
        public void Definir_ProfilRenseigne_ActuelVautCeProfil()
        {
            // Arrange
            var profil = new Profil(Guid.NewGuid(), "Marie", 0m, "tok");

            // Act
            Profil.Definir(profil);

            // Assert
            Assert.Same(profil, Profil.Actuel);

            // Nettoyage pour ne pas polluer les autres tests
            Profil.Vider();
        }

        [Fact]
        public void Vider_ActuelDevientNull()
        {
            // Arrange
            Profil.Definir(new Profil(Guid.NewGuid(), "Marie", 0m, "tok"));

            // Act
            Profil.Vider();

            // Assert
            Assert.Null(Profil.Actuel);
        }
    }

    // ---------------------------------------------------------------
    // Tests de la classe Annonce
    // ---------------------------------------------------------------
    public class AnnonceTests
    {
        [Fact]
        public void Constructeur_Complet_DefinitLesProprietes()
        {
            // Arrange
            var carte = new Carte("c1", "rare", "url", new Quote(10m, 1m, "EUR"));

            // Act
            var annonce = new Annonce("offre-42", 99.99m, carte);

            // Assert
            Assert.Equal("offre-42", annonce.OffreId);
            Assert.Equal(99.99m, annonce.Prix);
            Assert.Same(carte, annonce.Carte);
        }

        [Fact]
        public void Constructeur_Vide_ValeursParDefaut()
        {
            // Arrange & Act
            var annonce = new Annonce();

            // Assert
            Assert.Equal(string.Empty, annonce.OffreId);
            Assert.Equal(0m, annonce.Prix);
            Assert.NotNull(annonce.Carte);
        }

        [Fact]
        public void Setters_Modification_PriseEnCompte()
        {
            // Arrange
            var annonce = new Annonce();
            var carte = new Carte("c2", "legendary", "url", new Quote(50m, 1m, "EUR"));

            // Act
            annonce.OffreId = "offre-7";
            annonce.Prix = 12.5m;
            annonce.Carte = carte;

            // Assert
            Assert.Equal("offre-7", annonce.OffreId);
            Assert.Equal(12.5m, annonce.Prix);
            Assert.Same(carte, annonce.Carte);
        }
    }

    // ---------------------------------------------------------------
    // Tests de la classe Booster
    // ---------------------------------------------------------------
    public class BoosterTests
    {
        [Fact]
        public void Constructeur_DefinitIdEtListeVide()
        {
            // Arrange & Act
            var booster = new Booster(5);

            // Assert
            Assert.Equal(5, booster.Id);
            Assert.NotNull(booster.CollCartes);
            Assert.Empty(booster.CollCartes);
        }

        [Fact]
        public void CollCartes_AjoutDeCartes_ContientLesCartes()
        {
            // Arrange
            var booster = new Booster(1);
            var c1 = new Carte("c1", "common", "url", new Quote(1m, 0m, "EUR"));
            var c2 = new Carte("c2", "epic", "url", new Quote(3m, 0m, "EUR"));

            // Act
            booster.CollCartes.Add(c1);
            booster.CollCartes.Add(c2);

            // Assert
            Assert.Equal(2, booster.CollCartes.Count);
            Assert.Contains(booster.CollCartes, c => c.Id == "c2");
        }
    }

    // ---------------------------------------------------------------
    // Tests de la classe Collection
    // ---------------------------------------------------------------
    public class CollectionTests
    {
        [Fact]
        public void Proprietes_Affectation_RetrouveLesValeurs()
        {
            // Arrange
            var collection = new Collection();

            // Act
            collection.IdUtilisateur = 12;
            collection.IdCarte = "carte-99";
            collection.Quantite = 3;

            // Assert
            Assert.Equal(12, collection.IdUtilisateur);
            Assert.Equal("carte-99", collection.IdCarte);
            Assert.Equal(3, collection.Quantite);
        }
    }

    // ---------------------------------------------------------------
    // Tests de la classe Quote
    // ---------------------------------------------------------------
    public class QuoteTests
    {
        [Fact]
        public void Constructeur_DefinitPrixChangeEtDevise()
        {
            // Arrange & Act
            var quote = new Quote(42.10m, -1.5m, "EUR");

            // Assert
            Assert.Equal(42.10m, quote.Prix);
            Assert.Equal(-1.5m, quote.Change);
            Assert.Equal("EUR", quote.Currency);
        }

        [Fact]
        public void Setters_Modification_PriseEnCompte()
        {
            // Arrange
            var quote = new Quote(0m, 0m, "EUR");

            // Act
            quote.Prix = 7.77m;
            quote.Change = 0.5m;
            quote.Currency = "USD";

            // Assert
            Assert.Equal(7.77m, quote.Prix);
            Assert.Equal(0.5m, quote.Change);
            Assert.Equal("USD", quote.Currency);
        }
    }

    // ---------------------------------------------------------------
    // Tests de la classe Carte (partie non graphique uniquement)
    // ---------------------------------------------------------------
    public class CarteTests
    {
        [Fact]
        public void Constructeur_Complet_DefinitLesProprietes()
        {
            // Arrange
            var quote = new Quote(10m, 1m, "EUR");

            // Act
            var carte = new Carte("c1", "legendary", "https://img.example/c1.png", quote);

            // Assert
            Assert.Equal("c1", carte.Id);
            Assert.Equal("legendary", carte.Rarete);
            Assert.Equal("https://img.example/c1.png", carte.ImageUrl);
            Assert.Same(quote, carte.Quote);
        }

        [Fact]
        public void Setters_Modification_PriseEnCompte()
        {
            // Arrange
            var carte = new Carte();
            var quote = new Quote(5m, 0m, "EUR");

            // Act
            carte.Id = "c9";
            carte.Nom = "Daft Punk";
            carte.Nationalite = "FR";
            carte.Style = "Electro";
            carte.Rarete = "epic";
            carte.ImageUrl = "https://img.example/c9.png";
            carte.Quote = quote;

            // Assert
            Assert.Equal("c9", carte.Id);
            Assert.Equal("Daft Punk", carte.Nom);
            Assert.Equal("FR", carte.Nationalite);
            Assert.Equal("Electro", carte.Style);
            Assert.Equal("epic", carte.Rarete);
            Assert.Equal("https://img.example/c9.png", carte.ImageUrl);
            Assert.Same(quote, carte.Quote);
        }
    }

    // ---------------------------------------------------------------
    // Tests de la classe Rarete
    // ---------------------------------------------------------------
    public class RareteTests
    {
        [Fact]
        public void ValeursParDefaut_SontCorrectes()
        {
            // Arrange & Act
            var rarete = new Rarete();

            // Assert
            Assert.Equal(string.Empty, rarete.Id);
            Assert.Equal(string.Empty, rarete.Nom);
            Assert.Equal("#242424", rarete.CouleurFond);
            Assert.Equal("#FFFFFF", rarete.CouleurTexte);
            Assert.Equal("#888888", rarete.CouleurBordure);
            Assert.Equal("#DDDDDD", rarete.CouleurSecondaire);
            Assert.Equal("#000000", rarete.CouleurOmbre);
            Assert.Equal(0.4, rarete.OpaciteOmbre);
        }

        [Fact]
        public void Proprietes_Affectation_RetrouveLesValeurs()
        {
            // Arrange
            var rarete = new Rarete();

            // Act
            rarete.Id = "epic";
            rarete.Nom = "Epic";
            rarete.CouleurFond = "#784BD1";
            rarete.OpaciteOmbre = 0.8;

            // Assert
            Assert.Equal("epic", rarete.Id);
            Assert.Equal("Epic", rarete.Nom);
            Assert.Equal("#784BD1", rarete.CouleurFond);
            Assert.Equal(0.8, rarete.OpaciteOmbre);
        }
    }

    // ---------------------------------------------------------------
    // Tests de la classe Vitrine (nécessite la référence CommunityToolkit.Mvvm)
    // ---------------------------------------------------------------
    public class VitrineTests
    {
        [Fact]
        public void NouvelleVitrine_EstVide()
        {
            // Arrange & Act
            var vitrine = new Vitrine { Index = 0 };

            // Assert
            Assert.True(vitrine.EstVide);
            Assert.Null(vitrine.Carte);
        }

        [Fact]
        public void VitrineAvecCarte_NEstPasVide()
        {
            // Arrange
            var vitrine = new Vitrine { Index = 1 };
            var carte = new Carte("c1", "rare", "url", new Quote(10m, 1m, "EUR"));

            // Act
            vitrine.Carte = carte;

            // Assert
            Assert.False(vitrine.EstVide);
            Assert.Same(carte, vitrine.Carte);
        }

        [Fact]
        public void SetCarte_DeclenchePropertyChangedPourCarteEtEstVide()
        {
            // Arrange
            var vitrine = new Vitrine();
            var proprietes = new List<string>();
            vitrine.PropertyChanged += (s, e) => proprietes.Add(e.PropertyName!);

            // Act
            vitrine.Carte = new Carte("c1", "rare", "url", new Quote(10m, 1m, "EUR"));

            // Assert : la notification porte bien le nom des deux propriétés
            Assert.Contains(nameof(Vitrine.Carte), proprietes);
            Assert.Contains(nameof(Vitrine.EstVide), proprietes);
        }
    }

    // ---------------------------------------------------------------
    // Tests de la classe Artiste
    // ---------------------------------------------------------------
    public class ArtisteTests
    {
        [Fact]
        public void ValeursParDefaut_ChainesVides()
        {
            // Arrange & Act
            var artiste = new Artiste();

            // Assert
            Assert.Equal(string.Empty, artiste.Id);
            Assert.Equal(string.Empty, artiste.Nom);
            Assert.Equal(string.Empty, artiste.Nationalite);
            Assert.Equal(string.Empty, artiste.Drapeau);
            Assert.Equal(string.Empty, artiste.Style);
            Assert.Equal(string.Empty, artiste.Image);
        }

        [Fact]
        public void Proprietes_Affectation_RetrouveLesValeurs()
        {
            // Arrange
            var artiste = new Artiste();

            // Act
            artiste.Id = "a1";
            artiste.Nom = "Daft Punk";
            artiste.Nationalite = "FR";
            artiste.Drapeau = "🇫🇷";
            artiste.Style = "Electro";
            artiste.Image = "https://img.example/a1.png";

            // Assert
            Assert.Equal("a1", artiste.Id);
            Assert.Equal("Daft Punk", artiste.Nom);
            Assert.Equal("FR", artiste.Nationalite);
            Assert.Equal("🇫🇷", artiste.Drapeau);
            Assert.Equal("Electro", artiste.Style);
            Assert.Equal("https://img.example/a1.png", artiste.Image);
        }

        // ---------------------------------------------------------------
        // Faux serveur HTTP : renvoie des réponses préparées sans réseau.
        // On l'injecte dans ServiceApi via son constructeur HttpClient.
        // ---------------------------------------------------------------
        public class FauxServeurApi : HttpMessageHandler
        {
            // Réponse à renvoyer pour chaque route (ex. "auth/login")
            private readonly Dictionary<string, HttpResponseMessage> _reponses = new();

            // Toutes les requêtes reçues, pour vérifier ce que le service a envoyé
            public List<HttpRequestMessage> RequetesRecues { get; } = new();

            public void Preparer(string route, HttpStatusCode code, string json)
            {
                _reponses[route] = new HttpResponseMessage(code)
                {
                    Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
                };
            }

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request, CancellationToken cancellationToken)
            {
                RequetesRecues.Add(request);

                // Route sans query string : on retire "?..."
                var route = request.RequestUri!.PathAndQuery.Split('?')[0].TrimStart('/');

                if (_reponses.TryGetValue(route, out var reponse))
                    return Task.FromResult(reponse);

                // Route non préparée : 404 (le service l'ignore ou l'attrape)
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
            }
        }

        // ---------------------------------------------------------------
        // Tests de connexion / déconnexion de ServiceApi
        // ---------------------------------------------------------------
        public class ServiceApiAuthTests : IDisposable
        {
            private readonly FauxServeurApi _serveur = new();
            private readonly ServiceApi _service;

            public ServiceApiAuthTests()
            {
                _service = new ServiceApi(
                    http: new HttpClient(_serveur)
                    {
                        BaseAddress = new Uri("https://api-test.local/")
                    },
                    stockage: new StockageJetonsFaux()
                );

                Profil.Vider();
            }


            public void Dispose()
            {
                // Nettoyage pour ne pas polluer les autres tests
                Profil.Vider();
            }

            // JSON renvoyé par l'API en cas de connexion réussie
            private static string JsonConnexionOk(string token = "jeton-test") => $$"""
            {
              "accessToken": "{{token}}",
              "refreshToken": "refresh-123",
              "expiresIn": 3600,
              "user": {
                "id": "3f2b7c00-0000-0000-0000-000000000001",
                "username": "marie",
                "displayName": "Marie",
                "balance": 150.50
              }
            }
            """;

            // ---------------------------------------------------------------
            // CONNEXION
            // ---------------------------------------------------------------

            [Fact]
            public async Task SeConnecterAsync_IdentifiantsValides_RenvoieVrai()
            {
                // Arrange
                _serveur.Preparer("auth/login", HttpStatusCode.OK, JsonConnexionOk());

                // Act
                var resultat = await _service.SeConnecterAsync("marie", "motdepasse");

                // Assert
                Assert.True(resultat);
            }

            [Fact]
            public async Task SeConnecterAsync_IdentifiantsValides_DefinitProfilActuel()
            {
                // Arrange
                _serveur.Preparer("auth/login", HttpStatusCode.OK, JsonConnexionOk());

                // Act
                await _service.SeConnecterAsync("marie", "motdepasse");

                // Assert : le profil est créé avec les données du joueur
                Assert.NotNull(Profil.Actuel);
                Assert.Equal("Marie", Profil.Actuel.Nom);
                Assert.Equal(150.50m, Profil.Actuel.Argent);
                Assert.Equal("jeton-test", Profil.Actuel.Token);
            }

            [Fact]
            public async Task SeConnecterAsync_MauvaisMotDePasse_RenvoieFaux()
            {
                // Arrange
                _serveur.Preparer("auth/login", HttpStatusCode.Unauthorized, "{\"error\":\"bad credentials\"}");

                // Act
                var resultat = await _service.SeConnecterAsync("marie", "mauvais");

                // Assert
                Assert.False(resultat);
            }

            [Fact]
            public async Task SeConnecterAsync_Echec_AucunProfilDefini()
            {
                // Arrange
                _serveur.Preparer("auth/login", HttpStatusCode.Unauthorized, "{}");

                // Act
                await _service.SeConnecterAsync("marie", "mauvais");

                // Assert
                Assert.Null(Profil.Actuel);
            }

            [Fact]
            public async Task SeConnecterAsync_ReponseSansJeton_RenvoieFaux()
            {
                // Arrange : l'API répond 200 mais sans accessToken
                _serveur.Preparer("auth/login", HttpStatusCode.OK,
                    "{\"expiresIn\":3600,\"user\":null}");

                // Act
                var resultat = await _service.SeConnecterAsync("marie", "motdepasse");

                // Assert
                Assert.False(resultat);
                Assert.Null(Profil.Actuel);
            }

            [Fact]
            public async Task SeConnecterAsync_EnvoieIdentifiantsDansLaRequete()
            {
                // Arrange
                _serveur.Preparer("auth/login", HttpStatusCode.OK, JsonConnexionOk());

                // Act
                await _service.SeConnecterAsync("marie", "motdepasse");

                // Assert : le service a bien appelé la route auth/login
                Assert.Contains(_serveur.RequetesRecues,
                    r => r.Method == HttpMethod.Post && r.RequestUri!.PathAndQuery.StartsWith("/auth/login"));
            }

            [Fact]
            public async Task LoginAsync_EstUnAliasDeSeConnecterAsync()
            {
                // Arrange
                _serveur.Preparer("auth/login", HttpStatusCode.OK, JsonConnexionOk());

                // Act
                var resultat = await _service.LoginAsync("marie", "motdepasse");

                // Assert
                Assert.True(resultat);
                Assert.NotNull(Profil.Actuel);
            }

            // ---------------------------------------------------------------
            // INSCRIPTION
            // ---------------------------------------------------------------

            [Fact]
            public async Task InscrireAsync_Succes_RenvoieNull()
            {
                // Arrange
                _serveur.Preparer("auth/register", HttpStatusCode.OK, "{}");

                // Act
                var erreur = await _service.InscrireAsync("nouveau", "motdepasse", "Nouveau");

                // Assert
                Assert.Null(erreur);
            }

            [Fact]
            public async Task InscrireAsync_PseudoDejaPris_RenvoieMessageErreur()
            {
                // Arrange
                _serveur.Preparer("auth/register", HttpStatusCode.Conflict,
                    "{\"error\":\"username already taken\"}");

                // Act
                var erreur = await _service.InscrireAsync("marie", "motdepasse", "Marie");

                // Assert
                Assert.NotNull(erreur);
                Assert.Contains("username", erreur);
            }

            // ---------------------------------------------------------------
            // DÉCONNEXION
            // ---------------------------------------------------------------

            [Fact]
            public async Task SeDeconnecterAsync_ApresConnexion_SeTermineSansErreur()
            {
                // Arrange
                _serveur.Preparer("auth/login", HttpStatusCode.OK, JsonConnexionOk());
                await _service.SeConnecterAsync("marie", "motdepasse");

                // Act (ne doit pas lever d'exception)
                await _service.SeDeconnecterAsync();

                // Assert : rien à vérifier côté service (voir remarque sur Profil.Actuel)
                Assert.True(true);
            }

            [Fact]
            public async Task SeDeconnecterAsync_SansConnexion_SeTermineSansErreur()
            {
                // Act : déconnexion sans être connecté ne doit pas planter
                await _service.SeDeconnecterAsync();

                // Assert
                Assert.True(true);
            }

            [Fact]
            public async Task SeDeconnecterAsync_ProfilResteDefini()
            {
                // Arrange
                _serveur.Preparer("auth/login", HttpStatusCode.OK, JsonConnexionOk());
                await _service.SeConnecterAsync("marie", "motdepasse");

                // Act
                await _service.SeDeconnecterAsync();

                // Assert : comportement actuel du service, la déconnexion ne vide PAS Profil.Actuel
                Assert.NotNull(Profil.Actuel);

                // Nettoyage manuel, comme le ferait le ViewModel
                Profil.Vider();
                Assert.Null(Profil.Actuel);
            }
        }
    }
}