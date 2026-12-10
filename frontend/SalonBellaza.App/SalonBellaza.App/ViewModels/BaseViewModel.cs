using CommunityToolkit.Mvvm.ComponentModel;
using SalonBellaza.App.Services;


namespace SalonBelleza.App.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    private bool isBusy;

    [ObservableProperty]
    private string title = string.Empty;

    public bool IsNotBusy => !IsBusy;

    protected async Task EjecutarAsync(Func<Task> accion)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            await accion();
        }
        catch (ApiException ex)
        {
            await MostrarAlertaAsync("Aviso", ex.Message);
        }
        catch (HttpRequestException)
        {
            await MostrarAlertaAsync("Sin conexión", "No se pudo conectar con la API. Verifica que esté corriendo.");
        }
        catch (Exception ex)
        {
            await MostrarAlertaAsync("Error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    protected static Task MostrarAlertaAsync(string titulo, string mensaje)
    {
        return Shell.Current.DisplayAlertAsync(titulo, mensaje, "OK");
    }

    protected static Task<bool> ConfirmarAsync(string titulo, string mensaje)
    {
        return Shell.Current.DisplayAlertAsync(titulo, mensaje, "Sí", "No");
    }
}
