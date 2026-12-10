namespace SalonBellaza.App;

public partial class App : Application
{
    private readonly AppShell _shell;

    // AppShell llega por inyección de dependencias (ver MauiProgram)
    public App(AppShell shell)
    {
        InitializeComponent();

        // La identidad visual "Noir Rosé" está pensada para tema oscuro en todas las plataformas
        UserAppTheme = AppTheme.Dark;

        _shell = shell;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var ventana = new Window(_shell) { Title = "Salón de Belleza" };

#if WINDOWS
        // Tamaño mínimo para que el diseño responsivo no se rompa en escritorio
        ventana.MinimumWidth = 420;
        ventana.MinimumHeight = 640;
#endif
        return ventana;
    }
}
