using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

public partial class HorarioFormViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IHorarioService _horarioService;
    private readonly IEmpleadoService _empleadoService;
    private bool _inicializado;
    private int _idPendiente;
    private int _empleadoPendiente;

    public ObservableCollection<Empleado> Empleados { get; } = new ObservableCollection<Empleado>();
    public List<string> Dias { get; } = DiasSemana.Nombres.ToList();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsEdicion))]
    [NotifyPropertyChangedFor(nameof(PuedeElegirEmpleado))]
    private int id;

    [ObservableProperty] private Empleado? empleadoSeleccionado;
    [ObservableProperty] private string? diaSeleccionado;
    [ObservableProperty] private TimeSpan? horaInicio = new TimeSpan(8, 0, 0);
    [ObservableProperty] private TimeSpan? horaFin = new TimeSpan(17, 0, 0);
    [ObservableProperty] private bool isActive = true;

    public bool EsEdicion => Id > 0;

    // El backend no permite cambiar el empleado de un horario existente (UpdateHorarioDto)
    public bool PuedeElegirEmpleado => !EsEdicion;

    public HorarioFormViewModel(IHorarioService horarioService, IEmpleadoService empleadoService)
    {
        _horarioService = horarioService;
        _empleadoService = empleadoService;
        Title = "Nuevo horario";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _idPendiente = LeerId(query);
        _empleadoPendiente = LeerId(query, "empleadoId");
        if (_idPendiente > 0)
            Title = "Editar horario";

        if (_inicializado && (_idPendiente > 0 || _empleadoPendiente > 0))
            _ = InicializarAsync();
    }

    public async Task InicializarAsync()
    {
        _inicializado = true;

        await EjecutarAsync(async () =>
        {
            var empleados = await _empleadoService.GetAllAsync();
            Horario? horario = _idPendiente > 0 ? await _horarioService.GetByIdAsync(_idPendiente) : null;

            Empleados.Clear();
            foreach (var emp in empleados.Where(e => e.IsActive || e.Id == horario?.EmpleadoId))
                Empleados.Add(emp);

            if (horario is not null)
            {
                Id = horario.Id;
                EmpleadoSeleccionado = Empleados.FirstOrDefault(e => e.Id == horario.EmpleadoId);
                DiaSeleccionado = DiasSemana.Nombre(horario.DiaSemana);
                HoraInicio = horario.HoraInicio.ToTimeSpan();
                HoraFin = horario.HoraFin.ToTimeSpan();
                IsActive = horario.IsActive;
            }
            else if (_empleadoPendiente > 0)
            {
                EmpleadoSeleccionado = Empleados.FirstOrDefault(e => e.Id == _empleadoPendiente);
            }
        });
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        var errores = new List<string>();
        if (EmpleadoSeleccionado is null) errores.Add("Selecciona un empleado.");
        var dia = DiaSeleccionado is null ? 0 : Dias.IndexOf(DiaSeleccionado) + 1;
        if (dia < 1 || dia > 7) errores.Add("Selecciona el día de la semana.");
        if (HoraInicio is null || HoraFin is null) errores.Add("Indica la hora de inicio y de fin.");
        else if (HoraFin <= HoraInicio) errores.Add("La hora de fin debe ser posterior a la hora de inicio.");

        if (!await ValidarAsync(errores))
            return;

        var inicio = TimeOnly.FromTimeSpan(HoraInicio!.Value);
        var fin = TimeOnly.FromTimeSpan(HoraFin!.Value);

        await EjecutarAsync(async () =>
        {
            if (EsEdicion)
            {
                await _horarioService.UpdateAsync(Id, new HorarioUpdateRequest
                {
                    DiaSemana = dia,
                    HoraInicio = inicio,
                    HoraFin = fin,
                    IsActive = IsActive
                });
            }
            else
            {
                await _horarioService.CreateAsync(new HorarioRequest
                {
                    EmpleadoId = EmpleadoSeleccionado!.Id,
                    DiaSemana = dia,
                    HoraInicio = inicio,
                    HoraFin = fin
                });
            }

            await MostrarExitoAsync(EsEdicion ? "Horario actualizado." : "Horario registrado.");
            await Shell.Current.GoToAsync("..");
        });
    }

    [RelayCommand]
    private async Task CancelarAsync() => await Shell.Current.GoToAsync("..");
}
