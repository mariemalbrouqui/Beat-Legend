using Beat_Legend.Vues;
using Beat_Legend.VuesModeles;

namespace Beat_Legend;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        ParametresVueModeles.Instance.AppliquerTheme();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
