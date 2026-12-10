using Microsoft.Extensions.DependencyInjection;

namespace SalonBellaza.App;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    // Se recibe el contenedor de servicios y NO el AppShell directamente:
    // el Shell usa {StaticResource ...} de Colors.xaml/Styles.xaml, que solo existen
    // después de InitializeComponent(). Si se inyecta en el constructor, se construye antes
    // de cargar los recursos y lanza "StaticResource not found".
    public App(IServiceProvider services)
    {
        InitializeComponent();

        // La identidad visual "Noir Rosé" está pensada para tema oscuro en todas las plataformas
        UserAppTheme = AppTheme.Dark;

        _services = services;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Aquí los recursos de la aplicación ya están cargados
        var shell = _services.GetRequiredService<AppShell>();
        var ventana = new Window(shell) { Title = "Salón de Belleza" };

#if WINDOWS
        // Tamaño mínimo para que el diseño responsivo no se rompa en escritorio
        ventana.MinimumWidth = 420;
        ventana.MinimumHeight = 640;
#endif
        return ventana;
    }
}
