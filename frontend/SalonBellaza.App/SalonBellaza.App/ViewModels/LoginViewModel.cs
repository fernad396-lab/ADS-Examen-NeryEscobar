using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Services;
using SalonBellaza.App.Services.Interface;
using SalonBellaza.App.ViewModels;
using SalonBellaza.App.Models.Requests;



namespace SalonBellaza.App.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IUsuarioService _usuarioService;
    private readonly SesionService _sesion;

    [ObservableProperty]
    private string correo = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    public LoginViewModel(IUsuarioService usuarioService, SesionService sesion)
    {
        _usuarioService = usuarioService;
        _sesion = sesion;
        Title = "Iniciar sesión";
    }

    [RelayCommand]
    private async Task IngresarAsync()
    {
        if (string.IsNullOrWhiteSpace(Correo) || string.IsNullOrWhiteSpace(Password))
        {
            await MostrarAlertaAsync("Aviso", "Ingresa tu correo y contraseña.");
            return;
        }

        await EjecutarAsync(async () =>
        {
            var usuario = await _usuarioService.LoginAsync(new LoginRequest
            {
                Correo = Correo.Trim(),
                Password = Password
            });

            _sesion.IniciarSesion(usuario);
            Password = string.Empty;

            // "//" = ruta absoluta: reemplaza el login y no deja volver atrás
            await Shell.Current.GoToAsync("//clientes");
        });
    }
}
