using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;
using SalonBellaza.App.ViewModels;

namespace SalonBellaza.App.ViewModels;

public partial class ClienteFormViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IClienteService _clienteService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsEdicion))]
    private int id;

    [ObservableProperty]
    private string nombre = string.Empty;

    [ObservableProperty]
    private string telefono = string.Empty;

    [ObservableProperty]
    private string? correo;

    [ObservableProperty]
    private bool isActive = true;

    public bool EsEdicion => Id > 0;

    public ClienteFormViewModel(IClienteService clienteService)
    {
        _clienteService = clienteService;
        Title = "Nuevo cliente";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var valor) && int.TryParse(valor?.ToString(), out var idRecibido) && idRecibido > 0)
        {
            Title = "Editar cliente";
            _ = CargarAsync(idRecibido);
        }
    }

    private async Task CargarAsync(int idCliente)
    {
        await EjecutarAsync(async () =>
        {
            var cliente = await _clienteService.GetByIdAsync(idCliente);

            Id = cliente.Id;
            Nombre = cliente.Nombre;
            Telefono = cliente.Telefono;
            Correo = cliente.Correo;
            IsActive = cliente.IsActive;
        });
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        if (string.IsNullOrWhiteSpace(Nombre) || string.IsNullOrWhiteSpace(Telefono))
        {
            await MostrarAlertaAsync("Aviso", "Nombre y teléfono son obligatorios.");
            return;
        }

        var request = new ClienteRequest
        {
            Nombre = Nombre.Trim(),
            Telefono = Telefono.Trim(),
            Correo = string.IsNullOrWhiteSpace(Correo) ? null : Correo.Trim(),
            IsActive = IsActive
        };

        await EjecutarAsync(async () =>
        {
            if (EsEdicion)
                await _clienteService.UpdateAsync(Id, request);
            else
                await _clienteService.CreateAsync(request);

            await MostrarAlertaAsync("Listo", "Cliente guardado correctamente.");
            await Shell.Current.GoToAsync(".."); // Regresa a la lista
        });
    }

    [RelayCommand]
    private async Task CancelarAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
