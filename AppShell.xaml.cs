using Beat_Legend.Vues;

namespace Beat_Legend
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(InscriptionPage), typeof(InscriptionPage));
            Routing.RegisterRoute(nameof(AccueilPage), typeof(AccueilPage));
            Routing.RegisterRoute(nameof(CollectionPage), typeof(CollectionPage));
            Routing.RegisterRoute(nameof(EchangePage), typeof(EchangePage));
            Routing.RegisterRoute(nameof(EchangeChoixPage), typeof(EchangeChoixPage));
            Routing.RegisterRoute(nameof(EchangeFinalPage), typeof(EchangeFinalPage));
            Routing.RegisterRoute(nameof(ProfilPage), typeof(ProfilPage));
        }
    }
}
