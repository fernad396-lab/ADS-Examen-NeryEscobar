using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

public partial class EmpleadosViewModel : BaseViewModel
{
    private readonly IEmpleadoService _empleadoService;
    private readonly IEspecialidadService _especialidadService;
    private List<Empleado> _todos = new List<Empleado>();
    private static readonly Especialidad Todas = new Especialidad { Id = 0, Nombre = "Todas las especialidades" };

    public ObservableCollection<Empleado> Empleados { get; } = new ObservableCollection<Empleado>();
    public ObservableCollection<Especialidad> Especialidades { get; } = new ObservableCollection<Especialidad>();

    [ObservableProperty] private string textoBusqueda = string.Empty;
    [ObservableProperty] private Especialidad? especialidadFiltro;
    [ObservableProperty] private string resumen = string.Empty;

    public EmpleadosViewModel(IEmpleadoService empleadoService, IEspecialidadService especialidadService)
    {
        _empleadoService = empleadoService;
        _especialidadService = especialidadService;
        Title = "Empleados";
    }

    partial void OnTextoBusquedaChanged(string value) => AplicarFiltro();
    partial void OnEspecialidadFiltroChanged(Especialidad? value) => AplicarFiltro();

    [RelayCommand]
    private async Task CargarAsync()
    {
        ActualizarRol();
        await EjecutarAsync(async () =>
        {
            var empleadosTask = _empleadoService.GetAllAsync();
            var especialidadesTask = _especialidadService.GetAllAsync();
            await Task.WhenAll(empleadosTask, especialidadesTask);

            _todos = empleadosTask.Result;

            var seleccion = EspecialidadFiltro?.Id ?? 0;
            Especialidades.Clear();
            Especialidades.Add(Todas);
            foreach (var esp in especialidadesTask.Result)
                Especialidades.Add(esp);

            EspecialidadFiltro = Especialidades.FirstOrDefault(e => e.Id == seleccion) ?? Todas;
        });

        AplicarFiltro();
    }

    // Búsqueda local por nombre o código + filtro por especialidad
    private void AplicarFiltro()
    {
        var texto = TextoBusqueda?.Trim() ?? string.Empty;
        var idEspecialidad = EspecialidadFiltro?.Id ?? 0;

        var filtrados = _todos.Where(e =>
            (texto.Length == 0
                || e.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)
                || e.Codigo.Contains(texto, StringComparison.OrdinalIgnoreCase))
            && (idEspecialidad == 0 || e.EspecialidadId == idEspecialidad)).ToList();

        Empleados.Clear();
        foreach (var empleado in filtrados)
            Empleados.Add(empleado);

        Resumen = $"{filtrados.Count} de {_todos.Count} empleados · {_todos.Count(e => e.IsActive)} activos";
    }

    [RelayCommand]
    private async Task NuevoAsync() => await Shell.Current.GoToAsync("empleadoform");

    [RelayCommand]
    private async Task EditarAsync(Empleado empleado) => await Shell.Current.GoToAsync($"empleadoform?id={empleado.Id}");

    [RelayCommand]
    private async Task VerHorariosAsync(Empleado empleado) => await Shell.Current.GoToAsync($"//horarios?empleadoId={empleado.Id}");

    [RelayCommand]
    private async Task DesactivarAsync(Empleado empleado)
    {
        if (!empleado.IsActive)
        {
            await MostrarAlertaAsync("Aviso", "Este empleado ya está inactivo.");
            return;
        }

        if (!await ConfirmarAsync("Desactivar empleado", $"¿Desactivar a {empleado.Nombre}? No podrá recibir nuevas citas.", "Sí, desactivar"))
            return;

        if (await EjecutarAsync(() => _empleadoService.DeleteAsync(empleado.Id)))
        {
            await MostrarExitoAsync($"{empleado.Nombre} fue desactivado.");
            await CargarAsync();
        }
    }

    // Eliminación definitiva (solo Admin). La API la rechaza si tiene registros relacionados.
    [RelayCommand]
    private async Task EliminarAsync(Empleado empleado)
    {
        if (!await ConfirmarAsync("Eliminar definitivamente",
                $"¿Eliminar {empleado.Nombre}? Esta acción no se puede deshacer. Si tiene registros relacionados no se podrá eliminar; en ese caso desactívalo.",
                "Sí, eliminar"))
            return;

        if (await EjecutarAsync(() => _empleadoService.EliminarAsync(empleado.Id)))
        {
            await MostrarExitoAsync("Registro eliminado definitivamente.");
            await CargarAsync();
        }
    }
}
