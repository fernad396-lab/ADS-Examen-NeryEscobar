using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

// Detalle de una cita con sus acciones de estado: confirmar, reprogramar, cancelar y cobrar
public partial class CitaDetalleViewModel : BaseViewModel, IQueryAttributable
{
    private readonly ICitaService _citaService;
    private int _id;

    public ObservableCollection<DetalleCita> Detalles { get; } = new ObservableCollection<DetalleCita>();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HayCita))]
    private Cita? cita;

    public bool HayCita => Cita is not null;

    public CitaDetalleViewModel(ICitaService citaService)
    {
        _citaService = citaService;
        Title = "Detalle de cita";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var id = LeerId(query);
        if (id > 0)
        {
            _id = id;
            Title = $"Cita #{id}";
        }
    }

    [RelayCommand]
    private async Task CargarAsync()
    {
        if (_id <= 0)
            return;

        await EjecutarAsync(async () =>
        {
            var resultado = await _citaService.GetByIdAsync(_id);
            Cita = resultado;

            Detalles.Clear();
            foreach (var detalle in resultado.Detalles)
                Detalles.Add(detalle);
        });
    }

    [RelayCommand]
    private async Task ConfirmarCitaAsync()
    {
        if (Cita is null) return;

        if (!await ConfirmarAsync("Confirmar cita", $"¿Confirmar la cita de {Cita.ClienteNombre} el {Cita.FechaTexto} a las {Cita.HoraInicio:HH:mm}?", "Sí, confirmar"))
            return;

        if (await EjecutarAsync(() => _citaService.ConfirmarAsync(_id)))
        {
            await MostrarExitoAsync("La cita fue confirmada.");
            await CargarAsync();
        }
    }

    [RelayCommand]
    private async Task CancelarCitaAsync()
    {
        if (Cita is null) return;

        if (!await ConfirmarAsync("Cancelar cita", $"¿Cancelar la cita de {Cita.ClienteNombre}? Esta acción no se puede deshacer.", "Sí, cancelar cita"))
            return;

        if (await EjecutarAsync(() => _citaService.CancelarAsync(_id)))
        {
            await MostrarExitoAsync("La cita fue cancelada.");
            await CargarAsync();
        }
    }

    [RelayCommand]
    private async Task ReprogramarAsync() => await Shell.Current.GoToAsync($"citaform?id={_id}");

    [RelayCommand]
    private async Task CobrarAsync() => await Shell.Current.GoToAsync($"pagoform?citaId={_id}");
}
