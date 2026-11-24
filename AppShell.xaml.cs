using Beat_Legend.Vues;

namespace Beat_Legend
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(InscriptionPage), typeof(InscriptionPage));
        }
    }
}
