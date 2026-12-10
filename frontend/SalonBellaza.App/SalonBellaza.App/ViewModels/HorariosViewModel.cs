using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

public partial class HorariosViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IHorarioService _horarioService;
    private readonly IEmpleadoService _empleadoService;
    private bool _actualizandoFiltros;
    private int _empleadoInicial;
    private static readonly Empleado Todos = new Empleado { Id = 0, Nombre = "Todos los empleados" };

    public ObservableCollection<Horario> Horarios { get; } = new ObservableCollection<Horario>();
    public ObservableCollection<Empleado> Empleados { get; } = new ObservableCollection<Empleado>();

    [ObservableProperty] private Empleado? empleadoFiltro;
    [ObservableProperty] private bool soloActivos = true;
    [ObservableProperty] private string resumen = string.Empty;

    private List<Horario> _todos = new List<Horario>();

    public HorariosViewModel(IHorarioService horarioService, IEmpleadoService empleadoService)
    {
        _horarioService = horarioService;
        _empleadoService = empleadoService;
        Title = "Horarios";
    }

    // Permite llegar filtrado desde Empleados: //horarios?empleadoId=3
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var empleadoId = LeerId(query, "empleadoId");
        if (empleadoId > 0)
            _empleadoInicial = empleadoId;
    }

    partial void OnEmpleadoFiltroChanged(Empleado? value)
    {
        if (!_actualizandoFiltros)
            CargarCommand.Execute(null);
    }

    partial void OnSoloActivosChanged(bool value) => AplicarFiltro();

    [RelayCommand]
    private async Task CargarAsync()
    {
        ActualizarRol();
        await EjecutarAsync(async () =>
        {
            var empleados = await _empleadoService.GetAllAsync();

            var seleccion = _empleadoInicial > 0 ? _empleadoInicial : EmpleadoFiltro?.Id ?? 0;
            _empleadoInicial = 0;

            _actualizandoFiltros = true;
            Empleados.Clear();
            Empleados.Add(Todos);
            foreach (var emp in empleados)
                Empleados.Add(emp);
            EmpleadoFiltro = Empleados.FirstOrDefault(e => e.Id == seleccion) ?? Todos;
            _actualizandoFiltros = false;

            // GET api/horario?empleadoId=
            _todos = await _horarioService.GetAllAsync(seleccion > 0 ? seleccion : null);
        });

        _actualizandoFiltros = false;
        AplicarFiltro();
    }

    private void AplicarFiltro()
    {
        var filtrados = _todos
            .Where(h => !SoloActivos || h.IsActive)
            .OrderBy(h => h.EmpleadoNombre)
            .ThenBy(h => h.DiaSemana)
            .ThenBy(h => h.HoraInicio)
            .ToList();

        Horarios.Clear();
        foreach (var horario in filtrados)
            Horarios.Add(horario);

        var horas = filtrados.Where(h => h.IsActive).Sum(h => (h.HoraFin - h.HoraInicio).TotalHours);
        Resumen = $"{filtrados.Count} turnos · {horas:0.#} horas semanales";
    }

    [RelayCommand]
    private async Task NuevoAsync()
    {
        var empleadoId = EmpleadoFiltro?.Id ?? 0;
        await Shell.Current.GoToAsync(empleadoId > 0 ? $"horarioform?empleadoId={empleadoId}" : "horarioform");
    }

    [RelayCommand]
    private async Task EditarAsync(Horario horario) => await Shell.Current.GoToAsync($"horarioform?id={horario.Id}");

    [RelayCommand]
    private async Task DesactivarAsync(Horario horario)
    {
        if (!horario.IsActive)
        {
            await MostrarAlertaAsync("Aviso", "Este horario ya está inactivo.");
            return;
        }

        if (!await ConfirmarAsync("Desactivar horario", $"¿Desactivar el turno del {horario.DiaTexto} ({horario.RangoTexto}) de {horario.EmpleadoNombre}?", "Sí, desactivar"))
            return;

        if (await EjecutarAsync(() => _horarioService.DeleteAsync(horario.Id)))
        {
            await MostrarExitoAsync("Horario desactivado.");
            await CargarAsync();
        }
    }

    // Eliminación definitiva (solo Admin). La API la rechaza si tiene registros relacionados.
    [RelayCommand]
    private async Task EliminarAsync(Horario horario)
    {
        if (!await ConfirmarAsync("Eliminar definitivamente",
                $"¿Eliminar el turno del {horario.DiaTexto} de {horario.EmpleadoNombre}? Esta acción no se puede deshacer. Si tiene registros relacionados no se podrá eliminar; en ese caso desactívalo.",
                "Sí, eliminar"))
            return;

        if (await EjecutarAsync(() => _horarioService.EliminarAsync(horario.Id)))
        {
            await MostrarExitoAsync("Registro eliminado definitivamente.");
            await CargarAsync();
        }
    }
}
