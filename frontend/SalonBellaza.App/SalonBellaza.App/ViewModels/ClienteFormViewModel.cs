using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Helpers;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.ViewModels;

public partial class ClienteFormViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IClienteService _clienteService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsEdicion))]
    [NotifyPropertyChangedFor(nameof(MostrarEstado))]
    private int id;

    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private string telefono = string.Empty;
    [ObservableProperty] private string? correo;
    [ObservableProperty] private bool isActive = true;
    [ObservableProperty] private string subtitulo = "Registra los datos de contacto del cliente.";

    public bool EsEdicion => Id > 0;

    // Solo el Admin puede activar/desactivar clientes
    public bool MostrarEstado => EsEdicion && (Sesion?.EsAdmin ?? false);

    public ClienteFormViewModel(IClienteService clienteService)
    {
        _clienteService = clienteService;
        Title = "Nuevo cliente";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var idRecibido = LeerId(query);
        if (idRecibido > 0)
        {
            Title = "Editar cliente";
            Subtitulo = "Actualiza la información o el estado del cliente.";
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
        var errores = new List<string>();
        if (Validacion.Vacio(Nombre)) errores.Add("El nombre es obligatorio.");
        else if (Nombre.Trim().Length > 100) errores.Add("El nombre no puede superar 100 caracteres.");
        if (Validacion.Vacio(Telefono)) errores.Add("El teléfono es obligatorio.");
        else if (!Validacion.EsTelefono(Telefono)) errores.Add("El teléfono solo admite números, espacios, guiones y + (7 a 20 caracteres).");
        if (!Validacion.Vacio(Correo) && !Validacion.EsCorreo(Correo)) errores.Add("El correo no tiene un formato válido.");

        if (!await ValidarAsync(errores))
            return;

        var request = new ClienteRequest
        {
            Nombre = Nombre.Trim(),
            Telefono = Telefono.Trim(),
            Correo = Validacion.NuloSiVacio(Correo),
            IsActive = IsActive
        };

        await EjecutarAsync(async () =>
        {
            if (EsEdicion)
                await _clienteService.UpdateAsync(Id, request);
            else
                await _clienteService.CreateAsync(request);

            await MostrarExitoAsync(EsEdicion ? "Cliente actualizado correctamente." : "Cliente registrado correctamente.");
            await Shell.Current.GoToAsync(".."); // Regresa a la lista
        });
    }

    [RelayCommand]
    private async Task CancelarAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
