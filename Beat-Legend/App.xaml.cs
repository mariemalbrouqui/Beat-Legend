using Beat_Legend.Services;
using Beat_Legend.Vues;
using Beat_Legend.VuesModeles;

namespace Beat_Legend;

public partial class App : Application
{

    public App()
    {
        ServiceApi.Instance = new ServiceApi(stockage: new StockageJetonsSecurise(), notifications: ServiceNotificationsApi.Instance);
        InitializeComponent();
        ParametresVueModeles.Instance.AppliquerTheme();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

}
