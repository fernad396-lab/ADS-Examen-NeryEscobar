using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

public partial class ClientesViewModel : BaseViewModel
{
    private readonly IClienteService _clienteService;

    // ObservableCollection avisa a la vista cuando se agregan o quitan elementos
    public ObservableCollection<Cliente> Clientes { get; } = new ObservableCollection<Cliente>();

    [ObservableProperty]
    private string textoBusqueda = string.Empty;

    [ObservableProperty]
    private string resumen = string.Empty;

    public ClientesViewModel(IClienteService clienteService)
    {
        _clienteService = clienteService;
        Title = "Clientes";
    }

    // Si se borra el texto de búsqueda se vuelve a mostrar todo
    partial void OnTextoBusquedaChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value) && !IsBusy)
            CargarCommand.Execute(null);
    }

    [RelayCommand]
    private async Task CargarAsync()
    {
        ActualizarRol();
        await EjecutarAsync(async () =>
        {
            // Si el texto es numérico se busca por teléfono, si no por nombre (GET api/cliente?nombre=&telefono=)
            var texto = TextoBusqueda?.Trim();
            var esTelefono = !string.IsNullOrEmpty(texto) && texto.All(c => char.IsDigit(c) || c == '-');

            var lista = await _clienteService.GetAllAsync(
                esTelefono ? null : texto,
                esTelefono ? texto : null);

            Clientes.Clear();
            foreach (var cliente in lista)
                Clientes.Add(cliente);

            Resumen = $"{lista.Count} clientes · {lista.Count(c => c.IsActive)} activos";
        });
    }

    [RelayCommand]
    private async Task NuevoAsync()
    {
        await Shell.Current.GoToAsync("clienteform");
    }

    [RelayCommand]
    private async Task EditarAsync(Cliente cliente)
    {
        await Shell.Current.GoToAsync($"clienteform?id={cliente.Id}");
    }

    [RelayCommand]
    private async Task DesactivarAsync(Cliente cliente)
    {
        if (!cliente.IsActive)
        {
            await MostrarAlertaAsync("Aviso", "Este cliente ya está inactivo.");
            return;
        }

        if (!await ConfirmarAsync("Desactivar cliente", $"¿Desactivar a {cliente.Nombre}? Ya no podrá agendar nuevas citas.", "Sí, desactivar"))
            return;

        if (await EjecutarAsync(() => _clienteService.DeleteAsync(cliente.Id)))
        {
            await MostrarExitoAsync($"{cliente.Nombre} fue desactivado.");
            await CargarAsync();
        }
    }

    // Eliminación definitiva (solo Admin). La API la rechaza si tiene registros relacionados.
    [RelayCommand]
    private async Task EliminarAsync(Cliente cliente)
    {
        if (!await ConfirmarAsync("Eliminar definitivamente",
                $"¿Eliminar {cliente.Nombre}? Esta acción no se puede deshacer. Si tiene registros relacionados no se podrá eliminar; en ese caso desactívalo.",
                "Sí, eliminar"))
            return;

        if (await EjecutarAsync(() => _clienteService.EliminarAsync(cliente.Id)))
        {
            await MostrarExitoAsync("Registro eliminado definitivamente.");
            await CargarAsync();
        }
    }
}
