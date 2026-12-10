using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

// Agenda de citas con filtros por fecha, estado y empleado (GET api/cita?fecha=&estado=&empleadoId=)
public partial class CitasViewModel : BaseViewModel
{
    private readonly ICitaService _citaService;
    private readonly IEmpleadoService _empleadoService;
    private bool _filtrosCargados;
    private static readonly Empleado TodosEmpleados = new Empleado { Id = 0, Nombre = "Todos los empleados" };

    public ObservableCollection<Cita> Citas { get; } = new ObservableCollection<Cita>();
    public ObservableCollection<Empleado> Empleados { get; } = new ObservableCollection<Empleado>();

    public List<OpcionFiltro> Estados { get; } = new List<OpcionFiltro>
    {
        new OpcionFiltro { Texto = "Todos los estados", Valor = null },
        new OpcionFiltro { Texto = "Pendiente", Valor = EstadosCita.Solicitud },
        new OpcionFiltro { Texto = "Confirmada", Valor = EstadosCita.Confirmada },
        new OpcionFiltro { Texto = "Completada", Valor = EstadosCita.Completada },
        new OpcionFiltro { Texto = "Cancelada", Valor = EstadosCita.Cancelada }
    };

    [ObservableProperty] private bool filtrarPorFecha;
    [ObservableProperty] private DateTime? fecha = DateTime.Today;
    [ObservableProperty] private OpcionFiltro? estadoFiltro;
    [ObservableProperty] private Empleado? empleadoFiltro;
    [ObservableProperty] private string resumen = string.Empty;

    public CitasViewModel(ICitaService citaService, IEmpleadoService empleadoService)
    {
        _citaService = citaService;
        _empleadoService = empleadoService;
        Title = "Citas";
        EstadoFiltro = Estados[0];
    }

    [RelayCommand]
    private async Task CargarAsync()
    {
        await EjecutarAsync(async () =>
        {
            if (!_filtrosCargados)
            {
                var empleados = await _empleadoService.GetAllAsync();
                Empleados.Clear();
                Empleados.Add(TodosEmpleados);
                foreach (var emp in empleados)
                    Empleados.Add(emp);
                EmpleadoFiltro = TodosEmpleados;
                _filtrosCargados = true;
            }

            DateOnly? fechaFiltro = FiltrarPorFecha && Fecha.HasValue ? DateOnly.FromDateTime(Fecha.Value) : null;
            int? empleadoId = EmpleadoFiltro is { Id: > 0 } filtroEmpleado ? filtroEmpleado.Id : null;

            var lista = await _citaService.GetAllAsync(fechaFiltro, EstadoFiltro?.Valor, empleadoId);

            Citas.Clear();
            foreach (var cita in lista)
                Citas.Add(cita);

            var porCobrar = lista.Where(c => c.PuedePagar).Sum(c => c.TotalPagar);
            Resumen = $"{lista.Count} citas · L {porCobrar:N2} por cobrar";
        });
    }

    [RelayCommand]
    private async Task LimpiarFiltrosAsync()
    {
        FiltrarPorFecha = false;
        Fecha = DateTime.Today;
        EstadoFiltro = Estados[0];
        EmpleadoFiltro = TodosEmpleados;
        await CargarAsync();
    }

    [RelayCommand]
    private async Task HoyAsync()
    {
        FiltrarPorFecha = true;
        Fecha = DateTime.Today;
        await CargarAsync();
    }

    [RelayCommand]
    private async Task NuevaAsync() => await Shell.Current.GoToAsync("citaform");

    [RelayCommand]
    private async Task VerDetalleAsync(Cita cita) => await Shell.Current.GoToAsync($"citadetalle?id={cita.Id}");
}
