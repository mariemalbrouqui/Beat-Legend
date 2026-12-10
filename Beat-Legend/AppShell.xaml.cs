using Beat_Legend.Vues;
using Beat_Legend.VuesModeles;
using System.Security.Cryptography.X509Certificates;


namespace Beat_Legend
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();


            BindingContext = new SeDeconnecterVueModeles();

            //BindingContext = new DeconnexionVuesModeles();


            Routing.RegisterRoute(nameof(InscriptionPage), typeof(InscriptionPage));
            Routing.RegisterRoute(nameof(AccueilPage), typeof(AccueilPage));
            Routing.RegisterRoute(nameof(CollectionPage), typeof(CollectionPage));
            Routing.RegisterRoute(nameof(ProfilPage), typeof(ProfilPage));
            Routing.RegisterRoute(nameof(CollectionGeneralePage), typeof(CollectionGeneralePage));
            Routing.RegisterRoute(nameof(BoutiquePage), typeof(BoutiquePage));
            Routing.RegisterRoute(nameof(ConnexionPage), typeof(ConnexionPage));
            Routing.RegisterRoute(nameof(MiseEnVentePage), typeof(MiseEnVentePage));
            Routing.RegisterRoute(nameof(MesAnnoncesPage), typeof(MesAnnoncesPage));
            Routing.RegisterRoute(nameof(CarteDetailPage), typeof(CarteDetailPage));
            Routing.RegisterRoute(nameof(ModeEmploiPage), typeof(ModeEmploiPage));
        }
    }
}
      