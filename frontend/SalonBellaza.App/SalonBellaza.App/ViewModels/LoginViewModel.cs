using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Helpers;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IUsuarioService _usuarioService;
    private readonly SesionService _sesion;

    [ObservableProperty]
    private string correo = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextoVerPassword))]
    private bool ocultarPassword = true;

    public string TextoVerPassword => OcultarPassword ? "Mostrar" : "Ocultar";

    public LoginViewModel(IUsuarioService usuarioService, SesionService sesion)
    {
        _usuarioService = usuarioService;
        _sesion = sesion;
        Title = "Iniciar sesión";
    }

    [RelayCommand]
    private void AlternarPassword() => OcultarPassword = !OcultarPassword;

    [RelayCommand]
    private async Task IngresarAsync()
    {
        var errores = new List<string>();
        if (Validacion.Vacio(Correo)) errores.Add("Ingresa tu correo.");
        else if (!Validacion.EsCorreo(Correo)) errores.Add("El correo no tiene un formato válido.");
        if (Validacion.Vacio(Password)) errores.Add("Ingresa tu contraseña.");

        if (!await ValidarAsync(errores))
            return;

        await EjecutarAsync(async () =>
        {
            // POST api/usuario/login
            var usuario = await _usuarioService.LoginAsync(new LoginRequest
            {
                Correo = Correo.Trim(),
                Password = Password
            });

            _sesion.IniciarSesion(usuario);
            Password = string.Empty;

            // "//" = ruta absoluta: reemplaza el login y no deja volver atrás
            await Shell.Current.GoToAsync("//inicio");
        });
    }

    [RelayCommand]
    private async Task CrearCuentaAsync()
    {
        await Shell.Current.GoToAsync("registro");
    }
}
