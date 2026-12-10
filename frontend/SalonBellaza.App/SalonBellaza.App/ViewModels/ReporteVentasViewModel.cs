using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

// Reporte combinado (Citas + Empleados + Especialidades + Detalles + Pagos):
// GET api/reporte/ventas-por-empleado?desde=&hasta=
public partial class ReporteVentasViewModel : BaseViewModel
{
    private readonly IReporteService _reporteService;

    public ObservableCollection<ResumenEmpleado> Empleados { get; } = new ObservableCollection<ResumenEmpleado>();

    [ObservableProperty] private DateTime? desde = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    [ObservableProperty] private DateTime? hasta = DateTime.Today;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HayReporte))]
    private ReporteVentas? reporte;

    [ObservableProperty] private string totalIngresosTexto = "L 0.00";
    [ObservableProperty] private string ticketPromedioTexto = "L 0.00";
    [ObservableProperty] private string tasaCompletadasTexto = "0 %";
    [ObservableProperty] private double tasaCompletadas;
    [ObservableProperty] private string periodoTexto = string.Empty;
    [ObservableProperty] private string mejorEmpleadoTexto = "—";

    public bool HayReporte => Reporte is not null;

    public ReporteVentasViewModel(IReporteService reporteService)
    {
        _reporteService = reporteService;
        Title = "Reportes";
    }

    [RelayCommand]
    private async Task GenerarAsync()
    {
        var errores = new List<string>();
        if (Desde is null || Hasta is null) errores.Add("Selecciona el rango de fechas.");
        else if (Desde.Value.Date > Hasta.Value.Date) errores.Add("La fecha \"desde\" no puede ser mayor que \"hasta\".");

        if (!await ValidarAsync(errores))
            return;

        await EjecutarAsync(async () =>
        {
            var resultado = await _reporteService.GetVentasPorEmpleadoAsync(
                DateOnly.FromDateTime(Desde!.Value),
                DateOnly.FromDateTime(Hasta!.Value));

            var ordenados = resultado.Empleados.OrderByDescending(e => e.TotalIngresos).ThenByDescending(e => e.TotalCitas).ToList();
            var maximo = ordenados.Count == 0 ? 0 : ordenados.Max(e => e.TotalIngresos);

            Empleados.Clear();
            for (var i = 0; i < ordenados.Count; i++)
            {
                ordenados[i].Posicion = i + 1;
                ordenados[i].Proporcion = maximo == 0 ? 0 : (double)(ordenados[i].TotalIngresos / maximo);
                Empleados.Add(ordenados[i]);
            }

            TotalIngresosTexto = $"L {resultado.TotalIngresos:N2}";
            TicketPromedioTexto = resultado.TotalCitasCompletadas == 0
                ? "L 0.00"
                : $"L {resultado.TotalIngresos / resultado.TotalCitasCompletadas:N2}";
            TasaCompletadas = resultado.TotalCitas == 0 ? 0 : (double)resultado.TotalCitasCompletadas / resultado.TotalCitas;
            TasaCompletadasTexto = $"{TasaCompletadas * 100:0} %";
            PeriodoTexto = $"{resultado.Desde.ToString("dd MMM yyyy", Texto.Cultura)} — {resultado.Hasta.ToString("dd MMM yyyy", Texto.Cultura)}";
            MejorEmpleadoTexto = ordenados.FirstOrDefault(e => e.TotalIngresos > 0)?.Nombre ?? "—";
            Reporte = resultado;
        });
    }

    [RelayCommand]
    private async Task RangoRapidoAsync(string rango)
    {
        var hoy = DateTime.Today;
        Hasta = hoy;
        Desde = rango switch
        {
            "hoy" => hoy,
            "semana" => hoy.AddDays(-6),
            "anio" => new DateTime(hoy.Year, 1, 1),
            _ => new DateTime(hoy.Year, hoy.Month, 1)
        };

        await GenerarAsync();
    }
}
