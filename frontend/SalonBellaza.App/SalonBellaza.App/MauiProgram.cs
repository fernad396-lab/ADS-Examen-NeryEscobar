using Microsoft.Extensions.Logging;
using SalonBellaza.App.Services;
using SalonBellaza.App.Services.Interface;
using SalonBellaza.App;
using SalonBellaza.App.ViewModels;
using SalonBellaza.App.View;
using SalonBellaza.App.Config;

namespace SalonBellaza.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // ---------- Servicios (Singleton: una sola instancia para toda la app) ----------
        builder.Services.AddSingleton(new HttpClient { BaseAddress = new Uri(EnvironmentConfig.BaseUrl) });
        builder.Services.AddSingleton<ApiService>();
        builder.Services.AddSingleton<SesionService>();
        builder.Services.AddSingleton<IUsuarioService, UsuarioService>();
        builder.Services.AddSingleton<IClienteService, ClienteService>();

        // ---------- Shell ----------
        builder.Services.AddSingleton<AppShell>();

        // ---------- ViewModels y Views (Transient: nuevos cada vez que se abren) ----------
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();

        builder.Services.AddTransient<ClientesViewModel>();
        builder.Services.AddTransient<ClientesPage>();

        builder.Services.AddTransient<ClienteFormViewModel>();
        builder.Services.AddTransient<ClienteFormPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
