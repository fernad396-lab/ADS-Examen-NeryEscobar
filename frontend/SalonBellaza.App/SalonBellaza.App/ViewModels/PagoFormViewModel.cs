using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

// Registrar pago: POST api/pago (la cita pasa a "Completada")
public partial class PagoFormViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IPagoService _pagoService;
    private readonly ICitaService _citaService;
    private int _citaPendiente;

    public ObservableCollection<Cita> CitasPorCobrar { get; } = new ObservableCollection<Cita>();
    public List<string> Metodos { get; } = MetodosPago.Todos.ToList();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HayCita))]
    private Cita? citaSeleccionada;

    [ObservableProperty] private string? metodoSeleccionado = "Efectivo";
    [ObservableProperty] private bool sinCitas;

    public bool HayCita => CitaSeleccionada is not null;

    public PagoFormViewModel(IPagoService pagoService, ICitaService citaService)
    {
        _pagoService = pagoService;
        _citaService = citaService;
        Title = "Registrar pago";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var citaId = LeerId(query, "citaId");
        if (citaId > 0)
            _citaPendiente = citaId;
    }

    public async Task InicializarAsync()
    {
        await EjecutarAsync(async () =>
        {
            // Citas que aún se pueden cobrar: no pagadas, ni canceladas ni completadas
            var citas = await _citaService.GetAllAsync();
            var porCobrar = citas.Where(c => c.PuedePagar).OrderBy(c => c.FechaCita).ThenBy(c => c.HoraInicio).ToList();

            CitasPorCobrar.Clear();
            foreach (var cita in porCobrar)
                CitasPorCobrar.Add(cita);

            SinCitas = porCobrar.Count == 0;
            CitaSeleccionada = _citaPendiente > 0
                ? CitasPorCobrar.FirstOrDefault(c => c.Id == _citaPendiente)
                : CitaSeleccionada is null ? null : CitasPorCobrar.FirstOrDefault(c => c.Id == CitaSeleccionada.Id);
        });
    }

    [RelayCommand]
    private async Task RegistrarAsync()
    {
        var errores = new List<string>();
        if (CitaSeleccionada is null) errores.Add("Selecciona la cita a cobrar.");
        if (string.IsNullOrWhiteSpace(MetodoSeleccionado)) errores.Add("Selecciona el método de pago.");

        if (!await ValidarAsync(errores))
            return;

        var cita = CitaSeleccionada!;
        if (!await ConfirmarAsync("Confirmar cobro", $"¿Registrar el pago de {cita.TotalTexto} de {cita.ClienteNombre} en {MetodoSeleccionado}?", "Sí, cobrar"))
            return;

        await EjecutarAsync(async () =>
        {
            var pago = await _pagoService.RegistrarAsync(new PagoRequest
            {
                CitaId = cita.Id,
                MetodoPago = MetodoSeleccionado!
            });

            await MostrarExitoAsync($"Pago #{pago.Id} registrado: {pago.MontoTexto} ({pago.MetodoPago}).\nLa cita #{pago.CitaId} quedó Completada.");
            await Shell.Current.GoToAsync("..");
        });
    }

    [RelayCommand]
    private async Task CancelarAsync() => await Shell.Current.GoToAsync("..");
}
