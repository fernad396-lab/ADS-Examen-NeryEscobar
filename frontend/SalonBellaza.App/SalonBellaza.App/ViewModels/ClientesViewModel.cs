using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Services.Interface;
using SalonBelleza.App.ViewModels;
using System.Collections.ObjectModel;

namespace SalonBelleza.App.ViewModels;

public partial class ClientesViewModel : BaseViewModel
{
    private readonly IClienteService _clienteService;

    // ObservableCollection avisa a la vista cuando se agregan o quitan elementos
    public ObservableCollection<Cliente> Clientes { get; } = new ObservableCollection<Cliente>();

    [ObservableProperty]
    private string textoBusqueda = string.Empty;

    public ClientesViewModel(IClienteService clienteService)
    {
        _clienteService = clienteService;
        Title = "Clientes";
    }

    [RelayCommand]
    private async Task CargarAsync()
    {
        await EjecutarAsync(async () =>
        {
        
            var texto = TextoBusqueda?.Trim();
            var esTelefono = !string.IsNullOrEmpty(texto) && texto.All(c => char.IsDigit(c) || c == '-');

            var lista = await _clienteService.GetAllAsync(
                esTelefono ? null : texto,
                esTelefono ? texto : null);

            Clientes.Clear();
            foreach (var cliente in lista)
                Clientes.Add(cliente);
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

        var confirmar = await ConfirmarAsync("Desactivar cliente", $"¿Desactivar a {cliente.Nombre}?");
        if (!confirmar)
            return;

        await EjecutarAsync(() => _clienteService.DeleteAsync(cliente.Id));
        await CargarAsync();
    }
}
