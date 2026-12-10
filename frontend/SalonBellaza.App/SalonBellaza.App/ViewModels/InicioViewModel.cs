using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Services;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

// Dashboard: resumen del día cruzando citas, pagos y clientes
public partial class InicioViewModel : BaseViewModel
{
    private readonly ICitaService _citaService;
    private readonly IPagoService _pagoService;
    private readonly IClienteService _clienteService;
    private readonly SesionService _sesion;

    public ObservableCollection<Cita> CitasDeHoy { get; } = new ObservableCollection<Cita>();

    [ObservableProperty] private string saludo = string.Empty;
    [ObservableProperty] private string nombreUsuario = string.Empty;
    [ObservableProperty] private string rolUsuario = string.Empty;
    [ObservableProperty] private string fechaHoy = string.Empty;

    [ObservableProperty] private int totalCitasHoy;
    [ObservableProperty] private int citasPendientes;
    [ObservableProperty] private int clientesActivos;
    [ObservableProperty] private string ingresosHoy = "L 0.00";
    [ObservableProperty] private int pagosHoy;
    [ObservableProperty] private double avanceDia;
    [ObservableProperty] private string avanceTexto = string.Empty;

    // Los accesos a Servicios, Equipo, Horarios y Reportes solo se muestran al Admin
    [ObservableProperty] private bool esAdmin;

    public InicioViewModel(ICitaService citaService, IPagoService pagoService, IClienteService clienteService, SesionService sesion)
    {
        _citaService = citaService;
        _pagoService = pagoService;
        _clienteService = clienteService;
        _sesion = sesion;
        Title = "Inicio";
    }

    [RelayCommand]
    private async Task CargarAsync()
    {
        var ahora = DateTime.Now;
        Saludo = ahora.Hour < 12 ? "Buenos días" : ahora.Hour < 19 ? "Buenas tardes" : "Buenas noches";
        NombreUsuario = _sesion.UsuarioActual?.NombreCompleto.Split(' ').FirstOrDefault() ?? "bienvenida";
        RolUsuario = _sesion.UsuarioActual?.Rol ?? string.Empty;
        EsAdmin = _sesion.EsAdmin;
        var fecha = ahora.ToString("dddd, dd 'de' MMMM yyyy", Texto.Cultura);
        FechaHoy = fecha.Length > 0 ? char.ToUpper(fecha[0]) + fecha.Substring(1) : fecha;

        await EjecutarAsync(async () =>
        {
            var hoy = DateOnly.FromDateTime(ahora);

            // Se consultan en paralelo tres controladores distintos
            var citasHoyTask = _citaService.GetAllAsync(fecha: hoy);
            var pendientesTask = _citaService.GetAllAsync(estado: EstadosCita.Solicitud);
            var pagosTask = _pagoService.GetAllAsync(hoy);
            var clientesTask = _clienteService.GetAllAsync();

            await Task.WhenAll(citasHoyTask, pendientesTask, pagosTask, clientesTask);

            var citasHoy = citasHoyTask.Result.Where(c => c.Estado != EstadosCita.Cancelada).ToList();
            var pagos = pagosTask.Result;

            TotalCitasHoy = citasHoy.Count;
            CitasPendientes = pendientesTask.Result.Count;
            ClientesActivos = clientesTask.Result.Count(c => c.IsActive);
            IngresosHoy = $"L {pagos.Sum(p => p.MontoPagado):N2}";
            PagosHoy = pagos.Count;

            var completadas = citasHoy.Count(c => c.Estado == EstadosCita.Completada);
            AvanceDia = citasHoy.Count == 0 ? 0 : (double)completadas / citasHoy.Count;
            AvanceTexto = citasHoy.Count == 0
                ? "No hay citas agendadas para hoy"
                : $"{completadas} de {citasHoy.Count} citas completadas";

            CitasDeHoy.Clear();
            foreach (var cita in citasHoy.OrderBy(c => c.HoraInicio))
                CitasDeHoy.Add(cita);
        });
    }

    // Navegación de los accesos rápidos (rutas del menú)
    [RelayCommand]
    private async Task IrAsync(string ruta)
    {
        if (!_sesion.PuedeEntrarA(ruta))
        {
            await MostrarAlertaAsync("Acceso restringido", "Tu rol no tiene acceso a esta sección.");
            return;
        }

        await Shell.Current.GoToAsync($"//{ruta}");
    }

    [RelayCommand]
    private async Task NuevaCitaAsync()
    {
        await Shell.Current.GoToAsync("citaform");
    }

    [RelayCommand]
    private async Task RegistrarPagoAsync()
    {
        await Shell.Current.GoToAsync("pagoform");
    }

    [RelayCommand]
    private async Task CerrarSesionAsync()
    {
        if (Shell.Current is AppShell shell)
            await shell.CerrarSesionAsync();
    }

    [RelayCommand]
    private async Task VerCitaAsync(Cita cita)
    {
        await Shell.Current.GoToAsync($"citadetalle?id={cita.Id}");
    }
}
