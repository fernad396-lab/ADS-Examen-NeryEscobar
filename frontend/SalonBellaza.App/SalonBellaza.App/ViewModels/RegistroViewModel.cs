using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Helpers;
using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.ViewModels;

// Crear cuenta: POST api/usuario
public partial class RegistroViewModel : BaseViewModel
{
    private readonly IUsuarioService _usuarioService;

    [ObservableProperty]
    private string nombreCompleto = string.Empty;

    [ObservableProperty]
    private string correo = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string confirmarPassword = string.Empty;

    [ObservableProperty]
    private string? rolSeleccionado = Roles.Recepcionista;

    public List<string> RolesDisponibles { get; } = Roles.Todos.ToList();

    public RegistroViewModel(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
        Title = "Crear cuenta";
    }

    [RelayCommand]
    private async Task CrearAsync()
    {
        var errores = new List<string>();
        if (Validacion.Vacio(NombreCompleto)) errores.Add("El nombre completo es obligatorio.");
        else if (NombreCompleto.Trim().Length > 100) errores.Add("El nombre no puede superar 100 caracteres.");
        if (!Validacion.EsCorreo(Correo)) errores.Add("Ingresa un correo válido.");
        if (Password.Length < 6) errores.Add("La contraseña debe tener al menos 6 caracteres.");
        if (Password != ConfirmarPassword) errores.Add("Las contraseñas no coinciden.");
        if (Validacion.Vacio(RolSeleccionado)) errores.Add("Selecciona un rol.");

        if (!await ValidarAsync(errores))
            return;

        await EjecutarAsync(async () =>
        {
            var usuario = await _usuarioService.CreateAsync(new UsuarioRequest
            {
                NombreCompleto = NombreCompleto.Trim(),
                Correo = Correo.Trim(),
                Password = Password,
                Rol = RolSeleccionado!
            });

            await MostrarExitoAsync($"Cuenta creada para {usuario.NombreCompleto}. Ya puedes iniciar sesión con {usuario.Correo}.");
            await Shell.Current.GoToAsync("..");
        });
    }

    [RelayCommand]
    private async Task VolverAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
