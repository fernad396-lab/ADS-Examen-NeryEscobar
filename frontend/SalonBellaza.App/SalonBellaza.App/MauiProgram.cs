using Microsoft.Extensions.Logging;
using SalonBellaza.App.Config;
using SalonBellaza.App.Services;
using SalonBellaza.App.Services.Interface;
using SalonBellaza.App.View;
using SalonBellaza.App.ViewModels;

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

        ConfigurarControlesSinBorde();

        // ---------- HTTP + servicios de API (Singleton: una sola instancia para toda la app) ----------
        builder.Services.AddSingleton(_ => CrearHttpClient());
        builder.Services.AddSingleton<ApiService>();
        builder.Services.AddSingleton<SesionService>();

        builder.Services.AddSingleton<IUsuarioService, UsuarioService>();
        builder.Services.AddSingleton<IClienteService, ClienteService>();
        builder.Services.AddSingleton<IEmpleadoService, EmpleadoService>();
        builder.Services.AddSingleton<IEspecialidadService, EspecialidadService>();
        builder.Services.AddSingleton<ICategoriaServicioService, CategoriaServicioService>();
        builder.Services.AddSingleton<IServicioService, ServicioService>();
        builder.Services.AddSingleton<IHorarioService, HorarioService>();
        builder.Services.AddSingleton<ICitaService, CitaService>();
        builder.Services.AddSingleton<IPagoService, PagoService>();
        builder.Services.AddSingleton<IReporteService, ReporteService>();

        // ---------- Shell ----------
        builder.Services.AddSingleton<AppShell>();

        // ---------- ViewModels y Views (Transient: nuevos cada vez que se abren) ----------
        // Acceso
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegistroViewModel>();
        builder.Services.AddTransient<RegistroPage>();

        // Dashboard
        builder.Services.AddTransient<InicioViewModel>();
        builder.Services.AddTransient<InicioPage>();

        // Clientes
        builder.Services.AddTransient<ClientesViewModel>();
        builder.Services.AddTransient<ClientesPage>();
        builder.Services.AddTransient<ClienteFormViewModel>();
        builder.Services.AddTransient<ClienteFormPage>();

        // Empleados
        builder.Services.AddTransient<EmpleadosViewModel>();
        builder.Services.AddTransient<EmpleadosPage>();
        builder.Services.AddTransient<EmpleadoFormViewModel>();
        builder.Services.AddTransient<EmpleadoFormPage>();

        // Especialidades
        builder.Services.AddTransient<EspecialidadesViewModel>();
        builder.Services.AddTransient<EspecialidadesPage>();
        builder.Services.AddTransient<EspecialidadFormViewModel>();
        builder.Services.AddTransient<EspecialidadFormPage>();

        // Categorías de servicio
        builder.Services.AddTransient<CategoriasViewModel>();
        builder.Services.AddTransient<CategoriasPage>();
        builder.Services.AddTransient<CategoriaFormViewModel>();
        builder.Services.AddTransient<CategoriaFormPage>();

        // Servicios
        builder.Services.AddTransient<ServiciosViewModel>();
        builder.Services.AddTransient<ServiciosPage>();
        builder.Services.AddTransient<ServicioFormViewModel>();
        builder.Services.AddTransient<ServicioFormPage>();

        // Horarios
        builder.Services.AddTransient<HorariosViewModel>();
        builder.Services.AddTransient<HorariosPage>();
        builder.Services.AddTransient<HorarioFormViewModel>();
        builder.Services.AddTransient<HorarioFormPage>();

        // Citas
        builder.Services.AddTransient<CitasViewModel>();
        builder.Services.AddTransient<CitasPage>();
        builder.Services.AddTransient<CitaFormViewModel>();
        builder.Services.AddTransient<CitaFormPage>();
        builder.Services.AddTransient<CitaDetalleViewModel>();
        builder.Services.AddTransient<CitaDetallePage>();

        // Pagos
        builder.Services.AddTransient<PagosViewModel>();
        builder.Services.AddTransient<PagosPage>();
        builder.Services.AddTransient<PagoFormViewModel>();
        builder.Services.AddTransient<PagoFormPage>();

        // Reportes
        builder.Services.AddTransient<ReporteVentasViewModel>();
        builder.Services.AddTransient<ReporteVentasPage>();

        // Usuarios
        builder.Services.AddTransient<UsuariosViewModel>();
        builder.Services.AddTransient<UsuariosPage>();
        builder.Services.AddTransient<UsuarioFormViewModel>();
        builder.Services.AddTransient<UsuarioFormPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }

    private static HttpClient CrearHttpClient()
    {
        var handler = new HttpClientHandler();

#if DEBUG
        // En desarrollo el certificado HTTPS de "localhost" no es de confianza en el emulador Android.
        // Solo se acepta para la máquina local; en Release se valida normalmente.
        handler.ServerCertificateCustomValidationCallback = (mensaje, certificado, cadena, errores) =>
            errores == System.Net.Security.SslPolicyErrors.None
            || mensaje.RequestUri?.Host is "localhost" or "10.0.2.2" or "127.0.0.1";
#endif

        return new HttpClient(handler)
        {
            BaseAddress = new Uri(EnvironmentConfig.UrlActual),
            Timeout = TimeSpan.FromSeconds(30)
        };
    }

    // Quita el subrayado (Android) y el borde (Windows) nativos: el borde lo dibuja el estilo "Campo"
    private static void ConfigurarControlesSinBorde()
    {
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("SinBorde", (handler, view) =>
        {
#if ANDROID
            handler.PlatformView.BackgroundTintList = global::Android.Content.Res.ColorStateList.ValueOf(global::Android.Graphics.Color.Transparent);
#elif WINDOWS
            handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
        });

        Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping("SinBorde", (handler, view) =>
        {
#if ANDROID
            handler.PlatformView.BackgroundTintList = global::Android.Content.Res.ColorStateList.ValueOf(global::Android.Graphics.Color.Transparent);
#elif WINDOWS
            handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
        });

        Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("SinBorde", (handler, view) =>
        {
#if ANDROID
            handler.PlatformView.BackgroundTintList = global::Android.Content.Res.ColorStateList.ValueOf(global::Android.Graphics.Color.Transparent);
#elif WINDOWS
            handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
        });

        Microsoft.Maui.Handlers.DatePickerHandler.Mapper.AppendToMapping("SinBorde", (handler, view) =>
        {
#if ANDROID
            handler.PlatformView.BackgroundTintList = global::Android.Content.Res.ColorStateList.ValueOf(global::Android.Graphics.Color.Transparent);
#elif WINDOWS
            handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
        });

        Microsoft.Maui.Handlers.TimePickerHandler.Mapper.AppendToMapping("SinBorde", (handler, view) =>
        {
#if ANDROID
            handler.PlatformView.BackgroundTintList = global::Android.Content.Res.ColorStateList.ValueOf(global::Android.Graphics.Color.Transparent);
#elif WINDOWS
            handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
        });
    }
}
