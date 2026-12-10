using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using SalonBellaza.App.Helpers;
using SalonBellaza.App.Services;

namespace SalonBellaza.App.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    private bool isBusy;

    [ObservableProperty]
    private string title = string.Empty;

    // Para el RefreshView (deslizar para actualizar)
    [ObservableProperty]
    private bool isRefreshing;

    public bool IsNotBusy => !IsBusy;

    // Rol del usuario en sesión: las acciones de administración (eliminar, desactivar) solo se muestran al Admin
    [ObservableProperty]
    private bool esAdmin;

    protected static SesionService? Sesion => IPlatformApplication.Current?.Services.GetService<SesionService>();

    protected void ActualizarRol() => EsAdmin = Sesion?.EsAdmin ?? false;

    protected BaseViewModel()
    {
        ActualizarRol();
    }

    // Ejecuta una acción mostrando el indicador de carga y traduciendo los errores a mensajes claros.
    // Devuelve true si la acción terminó sin errores.
    protected async Task<bool> EjecutarAsync(Func<Task> accion)
    {
        if (IsBusy)
        {
            IsRefreshing = false;
            return false;
        }

        try
        {
            IsBusy = true;
            await accion();
            return true;
        }
        catch (ApiException ex)
        {
            var titulo = ex.StatusCode switch
            {
                404 => "No encontrado",
                >= 500 => "Error del servidor",
                _ => "No se pudo completar"
            };
            await MostrarAlertaAsync(titulo, ex.Message);
        }
        catch (TaskCanceledException)
        {
            await MostrarAlertaAsync("Tiempo agotado", "La API tardó demasiado en responder. Intenta de nuevo.");
        }
        catch (HttpRequestException)
        {
            await MostrarAlertaAsync("Sin conexión", "No se pudo conectar con la API. Verifica que SalonBelleza.Api esté corriendo en https://localhost:7027.");
        }
        catch (Exception ex)
        {
            await MostrarAlertaAsync("Error inesperado", ex.Message);
        }
        finally
        {
            IsBusy = false;
            IsRefreshing = false;
        }

        return false;
    }

    protected static Task MostrarAlertaAsync(string titulo, string mensaje)
    {
        return Shell.Current.DisplayAlertAsync(titulo, mensaje, "Entendido");
    }

    protected static Task MostrarExitoAsync(string mensaje)
    {
        return Shell.Current.DisplayAlertAsync("¡Listo!", mensaje, "OK");
    }

    // Muestra los errores de validación; devuelve true si no hay errores
    protected static async Task<bool> ValidarAsync(List<string> errores)
    {
        if (errores.Count == 0)
            return true;

        await Shell.Current.DisplayAlertAsync("Revisa el formulario", Validacion.Mensaje(errores), "OK");
        return false;
    }

    protected static Task<bool> ConfirmarAsync(string titulo, string mensaje, string aceptar = "Sí, continuar")
    {
        return Shell.Current.DisplayAlertAsync(titulo, mensaje, aceptar, "Cancelar");
    }

    // Lee el parámetro "id" de la navegación de Shell (?id=5)
    protected static int LeerId(IDictionary<string, object> query, string clave = "id")
    {
        return query.TryGetValue(clave, out var valor) && int.TryParse(valor?.ToString(), out var id) ? id : 0;
    }
}
