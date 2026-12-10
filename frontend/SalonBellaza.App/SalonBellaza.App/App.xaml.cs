using SalonBellaza.App;

namespace SalonBellaza.App;

public partial class App : Application
{
    private readonly AppShell _shell;

    // AppShell llega por inyección de dependencias (ver MauiProgram)
    public App(AppShell shell)
    {
        InitializeComponent();
        _shell = shell;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(_shell);
    }
}
