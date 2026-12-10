using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

public partial class EspecialidadesViewModel : BaseViewModel
{
    private readonly IEspecialidadService _especialidadService;
    private List<Especialidad> _todas = new List<Especialidad>();

    public ObservableCollection<Especialidad> Especialidades { get; } = new ObservableCollection<Especialidad>();

    [ObservableProperty] private string textoBusqueda = string.Empty;
    [ObservableProperty] private string resumen = string.Empty;

    public EspecialidadesViewModel(IEspecialidadService especialidadService)
    {
        _especialidadService = especialidadService;
        Title = "Especialidades";
    }

    partial void OnTextoBusquedaChanged(string value) => AplicarFiltro();

    [RelayCommand]
    private async Task CargarAsync()
    {
        ActualizarRol();
        await EjecutarAsync(async () => _todas = await _especialidadService.GetAllAsync());
        AplicarFiltro();
    }

    private void AplicarFiltro()
    {
        var texto = TextoBusqueda?.Trim() ?? string.Empty;
        var filtradas = _todas.Where(e => texto.Length == 0
            || e.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)
            || (e.Descripcion ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();

        Especialidades.Clear();
        foreach (var esp in filtradas)
            Especialidades.Add(esp);

        Resumen = $"{filtradas.Count} especialidades · {_todas.Count(e => e.IsActive)} activas";
    }

    [RelayCommand]
    private async Task NuevoAsync() => await Shell.Current.GoToAsync("especialidadform");

    [RelayCommand]
    private async Task EditarAsync(Especialidad especialidad) => await Shell.Current.GoToAsync($"especialidadform?id={especialidad.Id}");

    [RelayCommand]
    private async Task DesactivarAsync(Especialidad especialidad)
    {
        if (!especialidad.IsActive)
        {
            await MostrarAlertaAsync("Aviso", "Esta especialidad ya está inactiva.");
            return;
        }

        if (!await ConfirmarAsync("Desactivar especialidad", $"¿Desactivar \"{especialidad.Nombre}\"?", "Sí, desactivar"))
            return;

        if (await EjecutarAsync(() => _especialidadService.DeleteAsync(especialidad.Id)))
        {
            await MostrarExitoAsync($"\"{especialidad.Nombre}\" fue desactivada.");
            await CargarAsync();
        }
    }

    // Eliminación definitiva (solo Admin). La API la rechaza si tiene registros relacionados.
    [RelayCommand]
    private async Task EliminarAsync(Especialidad especialidad)
    {
        if (!await ConfirmarAsync("Eliminar definitivamente",
                $"¿Eliminar \"{especialidad.Nombre}\"? Esta acción no se puede deshacer. Si tiene registros relacionados no se podrá eliminar; en ese caso desactívalo.",
                "Sí, eliminar"))
            return;

        if (await EjecutarAsync(() => _especialidadService.EliminarAsync(especialidad.Id)))
        {
            await MostrarExitoAsync("Registro eliminado definitivamente.");
            await CargarAsync();
        }
    }
}
