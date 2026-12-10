using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

// Pagos y corte de caja por día (GET api/pago?fecha=)
public partial class PagosViewModel : BaseViewModel
{
    private readonly IPagoService _pagoService;

    public ObservableCollection<Pago> Pagos { get; } = new ObservableCollection<Pago>();

    [ObservableProperty] private bool filtrarPorFecha = true;
    [ObservableProperty] private DateTime? fecha = DateTime.Today;
    [ObservableProperty] private string totalTexto = "L 0.00";
    [ObservableProperty] private string resumen = string.Empty;
    [ObservableProperty] private string efectivoTexto = "L 0.00";
    [ObservableProperty] private string tarjetaTexto = "L 0.00";
    [ObservableProperty] private string transferenciaTexto = "L 0.00";

    public PagosViewModel(IPagoService pagoService)
    {
        _pagoService = pagoService;
        Title = "Pagos";
    }

    [RelayCommand]
    private async Task CargarAsync()
    {
        await EjecutarAsync(async () =>
        {
            DateOnly? fechaFiltro = FiltrarPorFecha && Fecha.HasValue ? DateOnly.FromDateTime(Fecha.Value) : null;
            var lista = await _pagoService.GetAllAsync(fechaFiltro);

            Pagos.Clear();
            foreach (var pago in lista.OrderByDescending(p => p.FechaPago))
                Pagos.Add(pago);

            decimal Suma(string metodo) => lista.Where(p => p.MetodoPago == metodo).Sum(p => p.MontoPagado);

            TotalTexto = $"L {lista.Sum(p => p.MontoPagado):N2}";
            EfectivoTexto = $"L {Suma("Efectivo"):N2}";
            TarjetaTexto = $"L {Suma("Tarjeta"):N2}";
            TransferenciaTexto = $"L {Suma("Transferencia"):N2}";
            Resumen = fechaFiltro.HasValue
                ? $"{lista.Count} pagos el {fechaFiltro.Value.ToString("dd MMM yyyy", Texto.Cultura)}"
                : $"{lista.Count} pagos registrados en total";
        });
    }

    [RelayCommand]
    private async Task RegistrarAsync() => await Shell.Current.GoToAsync("pagoform");

    [RelayCommand]
    private async Task VerCitaAsync(Pago pago) => await Shell.Current.GoToAsync($"citadetalle?id={pago.CitaId}");
}
