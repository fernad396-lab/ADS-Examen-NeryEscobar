using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Models;
using SalonBellaza.App.Services;
using SalonBellaza.App.Services.Interface;
using System.Collections.ObjectModel;

namespace SalonBellaza.App.ViewModels;

public partial class UsuariosViewModel : BaseViewModel
{
    private readonly IUsuarioService _usuarioService;
    private readonly SesionService _sesion;
    private List<Usuario> _todos = new List<Usuario>();

    public ObservableCollection<Usuario> Usuarios { get; } = new ObservableCollection<Usuario>();

    [ObservableProperty] private string textoBusqueda = string.Empty;
    [ObservableProperty] private string resumen = string.Empty;

    public UsuariosViewModel(IUsuarioService usuarioService, SesionService sesion)
    {
        _usuarioService = usuarioService;
        _sesion = sesion;
        Title = "Usuarios";
    }

    partial void OnTextoBusquedaChanged(string value) => AplicarFiltro();

    [RelayCommand]
    private async Task CargarAsync()
    {
        ActualizarRol();
        await EjecutarAsync(async () => _todos = await _usuarioService.GetAllAsync());
        AplicarFiltro();
    }

    private void AplicarFiltro()
    {
        var texto = TextoBusqueda?.Trim() ?? string.Empty;
        var filtrados = _todos.Where(u => texto.Length == 0
            || u.NombreCompleto.Contains(texto, StringComparison.OrdinalIgnoreCase)
            || u.Correo.Contains(texto, StringComparison.OrdinalIgnoreCase)
            || u.Rol.Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();

        Usuarios.Clear();
        foreach (var usuario in filtrados)
            Usuarios.Add(usuario);

        Resumen = $"{filtrados.Count} usuarios · {_todos.Count(u => u.Rol == Roles.Admin)} administradores";
    }

    [RelayCommand]
    private async Task NuevoAsync() => await Shell.Current.GoToAsync("usuarioform");

    [RelayCommand]
    private async Task EditarAsync(Usuario usuario) => await Shell.Current.GoToAsync($"usuarioform?id={usuario.Id}");

    [RelayCommand]
    private async Task DesactivarAsync(Usuario usuario)
    {
        if (usuario.Id == _sesion.UsuarioActual?.Id)
        {
            await MostrarAlertaAsync("Aviso", "No puedes desactivar tu propia cuenta mientras tienes la sesión abierta.");
            return;
        }

        if (!usuario.IsActive)
        {
            await MostrarAlertaAsync("Aviso", "Este usuario ya está inactivo.");
            return;
        }

        if (!await ConfirmarAsync("Desactivar usuario", $"¿Desactivar a {usuario.NombreCompleto}? Ya no podrá iniciar sesión.", "Sí, desactivar"))
            return;

        if (await EjecutarAsync(() => _usuarioService.DeleteAsync(usuario.Id)))
        {
            await MostrarExitoAsync($"{usuario.NombreCompleto} fue desactivado.");
            await CargarAsync();
        }
    }

    // Eliminación definitiva (solo Admin). La API la rechaza si tiene registros relacionados.
    [RelayCommand]
    private async Task EliminarAsync(Usuario usuario)
    {
        if (usuario.Id == _sesion.UsuarioActual?.Id)
        {
            await MostrarAlertaAsync("Aviso", "No puedes eliminar tu propia cuenta mientras tienes la sesión abierta.");
            return;
        }

        if (!await ConfirmarAsync("Eliminar definitivamente",
                $"¿Eliminar {usuario.NombreCompleto}? Esta acción no se puede deshacer. Si tiene registros relacionados no se podrá eliminar; en ese caso desactívalo.",
                "Sí, eliminar"))
            return;

        if (await EjecutarAsync(() => _usuarioService.EliminarAsync(usuario.Id)))
        {
            await MostrarExitoAsync("Registro eliminado definitivamente.");
            await CargarAsync();
        }
    }
}
