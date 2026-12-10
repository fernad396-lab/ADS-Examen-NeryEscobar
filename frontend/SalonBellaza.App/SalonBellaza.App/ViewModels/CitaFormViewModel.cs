using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

// Crear cita (maestro + detalle de servicios) o reprogramarla (PUT api/cita/{id})
public partial class CitaFormViewModel : BaseViewModel, IQueryAttributable
{
    private readonly ICitaService _citaService;
    private readonly IClienteService _clienteService;
    private readonly IEmpleadoService _empleadoService;
    private readonly IServicioService _servicioService;
    private bool _inicializado;
    private int _idPendiente;

    public ObservableCollection<Cliente> Clientes { get; } = new ObservableCollection<Cliente>();
    public ObservableCollection<Empleado> Empleados { get; } = new ObservableCollection<Empleado>();
    public ObservableCollection<ServicioSeleccionable> Servicios { get; } = new ObservableCollection<ServicioSeleccionable>();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsEdicion))]
    [NotifyPropertyChangedFor(nameof(EsNueva))]
    private int id;

    [ObservableProperty] private Cliente? clienteSeleccionado;
    [ObservableProperty] private string clienteNombre = string.Empty;
    [ObservableProperty] private Empleado? empleadoSeleccionado;
    [ObservableProperty] private DateTime? fecha = DateTime.Today;
    [ObservableProperty] private TimeSpan? hora = new TimeSpan(9, 0, 0);
    [ObservableProperty] private string totalTexto = "L 0.00";
    [ObservableProperty] private string resumenSeleccion = "Ningún servicio seleccionado";
    [ObservableProperty] private string horaFinTexto = "--:--";

    public DateTime FechaMinima => DateTime.Today;
    public bool EsEdicion => Id > 0;
    public bool EsNueva => !EsEdicion;

    public CitaFormViewModel(ICitaService citaService, IClienteService clienteService, IEmpleadoService empleadoService, IServicioService servicioService)
    {
        _citaService = citaService;
        _clienteService = clienteService;
        _empleadoService = empleadoService;
        _servicioService = servicioService;
        Title = "Nueva cita";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _idPendiente = LeerId(query);
        if (_idPendiente > 0)
            Title = "Reprogramar cita";

        if (_inicializado && _idPendiente > 0)
            _ = InicializarAsync();
    }

    partial void OnHoraChanged(TimeSpan? value) => RecalcularTotales();

    public async Task InicializarAsync()
    {
        _inicializado = true;

        await EjecutarAsync(async () =>
        {
            var clientesTask = _clienteService.GetAllAsync();
            var empleadosTask = _empleadoService.GetAllAsync();
            var serviciosTask = _servicioService.GetAllAsync();
            await Task.WhenAll(clientesTask, empleadosTask, serviciosTask);

            Cita? cita = _idPendiente > 0 ? await _citaService.GetByIdAsync(_idPendiente) : null;
            var seleccionados = cita?.Detalles.Select(d => d.ServicioId).ToHashSet() ?? new HashSet<int>();

            Clientes.Clear();
            foreach (var cliente in clientesTask.Result.Where(c => c.IsActive))
                Clientes.Add(cliente);

            Empleados.Clear();
            foreach (var emp in empleadosTask.Result.Where(e => e.IsActive))
                Empleados.Add(emp);

            Servicios.Clear();
            foreach (var servicio in serviciosTask.Result.Where(s => s.IsActive || seleccionados.Contains(s.Id)).OrderBy(s => s.CategoriaNombre).ThenBy(s => s.Nombre))
                Servicios.Add(new ServicioSeleccionable(servicio, seleccionados.Contains(servicio.Id), RecalcularTotales));

            if (cita is not null)
            {
                Id = cita.Id;
                ClienteNombre = cita.ClienteNombre;
                ClienteSeleccionado = Clientes.FirstOrDefault(c => c.Id == cita.ClienteId);
                EmpleadoSeleccionado = Empleados.FirstOrDefault(e => e.Id == cita.EmpleadoId);
                Fecha = cita.FechaCita.ToDateTime(TimeOnly.MinValue);
                Hora = cita.HoraInicio.ToTimeSpan();
            }

            RecalcularTotales();
        });
    }

    // Vista previa de total y hora de fin (el backend hace el cálculo definitivo)
    private void RecalcularTotales()
    {
        var elegidos = Servicios.Where(s => s.Seleccionado).Select(s => s.Servicio).ToList();
        var total = elegidos.Sum(s => s.Precio);
        var minutos = elegidos.Sum(s => s.DuracionMinutos);

        TotalTexto = $"L {total:N2}";
        ResumenSeleccion = elegidos.Count == 0
            ? "Ningún servicio seleccionado"
            : $"{elegidos.Count} servicio(s) · {minutos} min";
        HoraFinTexto = Hora.HasValue && elegidos.Count > 0
            ? Hora.Value.Add(TimeSpan.FromMinutes(minutos)).ToString(@"hh\:mm")
            : "--:--";
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        var servicioIds = Servicios.Where(s => s.Seleccionado).Select(s => s.Servicio.Id).ToList();

        var errores = new List<string>();
        if (EsNueva && ClienteSeleccionado is null) errores.Add("Selecciona un cliente.");
        if (EmpleadoSeleccionado is null) errores.Add("Selecciona el empleado que atenderá.");
        if (Fecha is null) errores.Add("Selecciona la fecha de la cita.");
        else if (Fecha.Value.Date < DateTime.Today) errores.Add("No se pueden agendar citas en fechas pasadas.");
        if (Hora is null) errores.Add("Selecciona la hora de inicio.");

        // Si la cita es para hoy, la hora de inicio debe ser posterior a la hora actual
        var ahora = DateTime.Now;
        if (Fecha is not null && Hora is not null && Fecha.Value.Date == ahora.Date && Hora.Value <= ahora.TimeOfDay)
            errores.Add($"La hora {Hora.Value:hh\\:mm} ya pasó. Para hoy elige una hora posterior a las {ahora:HH:mm}.");

        if (servicioIds.Count == 0) errores.Add("Selecciona al menos un servicio.");

        // La cita no puede terminar después de la medianoche (misma regla que el backend)
        var minutos = Servicios.Where(s => s.Seleccionado).Sum(s => s.Servicio.DuracionMinutos);
        if (Hora is not null && servicioIds.Count > 0 && Hora.Value.Add(TimeSpan.FromMinutes(minutos)) >= TimeSpan.FromDays(1))
            errores.Add("Con esos servicios la cita terminaría después de la medianoche. Elige una hora más temprana.");

        if (!await ValidarAsync(errores))
            return;

        var fechaCita = DateOnly.FromDateTime(Fecha!.Value);
        var horaInicio = TimeOnly.FromTimeSpan(Hora!.Value);

        await EjecutarAsync(async () =>
        {
            Cita cita;
            if (EsEdicion)
            {
                cita = await _citaService.UpdateAsync(Id, new CitaUpdateRequest
                {
                    EmpleadoId = EmpleadoSeleccionado!.Id,
                    FechaCita = fechaCita,
                    HoraInicio = horaInicio,
                    ServicioIds = servicioIds
                });
            }
            else
            {
                cita = await _citaService.CreateAsync(new CitaRequest
                {
                    ClienteId = ClienteSeleccionado!.Id,
                    EmpleadoId = EmpleadoSeleccionado!.Id,
                    FechaCita = fechaCita,
                    HoraInicio = horaInicio,
                    ServicioIds = servicioIds
                });
            }

            await MostrarExitoAsync(
                $"Cita #{cita.Id} {(EsEdicion ? "reprogramada" : "agendada")} para {cita.ClienteNombre}\n" +
                $"{cita.FechaTexto} · {cita.RangoTexto}\nTotal: {cita.TotalTexto}");
            await Shell.Current.GoToAsync("..");
        });
    }

    [RelayCommand]
    private async Task CancelarAsync() => await Shell.Current.GoToAsync("..");
}
