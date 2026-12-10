using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalonBellaza.App.Helpers;
using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.ViewModels;

public partial class UsuarioFormViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IUsuarioService _usuarioService;

    public List<string> RolesDisponibles { get; } = Roles.Todos.ToList();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsEdicion))]
    [NotifyPropertyChangedFor(nameof(EsNuevo))]
    [NotifyPropertyChangedFor(nameof(EtiquetaPassword))]
    private int id;

    [ObservableProperty] private string nombreCompleto = string.Empty;
    [ObservableProperty] private string correo = string.Empty;
    [ObservableProperty] private string password = string.Empty;
    [ObservableProperty] private string? rolSeleccionado = Roles.Recepcionista;
    [ObservableProperty] private bool isActive = true;

    public bool EsEdicion => Id > 0;
    public bool EsNuevo => !EsEdicion;
    public string EtiquetaPassword => EsEdicion ? "NUEVA CONTRASEÑA (OPCIONAL)" : "CONTRASEÑA *";

    public UsuarioFormViewModel(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
        Title = "Nuevo usuario";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var idRecibido = LeerId(query);
        if (idRecibido <= 0)
            return;

        Title = "Editar usuario";
        _ = EjecutarAsync(async () =>
        {
            var usuario = await _usuarioService.GetByIdAsync(idRecibido);
            Id = usuario.Id;
            NombreCompleto = usuario.NombreCompleto;
            Correo = usuario.Correo;
            RolSeleccionado = usuario.Rol;
            IsActive = usuario.IsActive;
        });
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        var errores = new List<string>();
        if (Validacion.Vacio(NombreCompleto)) errores.Add("El nombre completo es obligatorio.");
        if (!Validacion.EsCorreo(Correo)) errores.Add("Ingresa un correo válido.");
        if (Validacion.Vacio(RolSeleccionado)) errores.Add("Selecciona un rol.");
        if (EsNuevo && Password.Length < 6) errores.Add("La contraseña debe tener al menos 6 caracteres.");
        if (EsEdicion && Password.Length > 0 && Password.Length < 6) errores.Add("La nueva contraseña debe tener al menos 6 caracteres.");

        if (!await ValidarAsync(errores))
            return;

        await EjecutarAsync(async () =>
        {
            if (EsEdicion)
            {
                await _usuarioService.UpdateAsync(Id, new UsuarioUpdateRequest
                {
                    NombreCompleto = NombreCompleto.Trim(),
                    Correo = Correo.Trim(),
                    Rol = RolSeleccionado!,
                    IsActive = IsActive,
                    NuevaPassword = Password.Length > 0 ? Password : null
                });
            }
            else
            {
                await _usuarioService.CreateAsync(new UsuarioRequest
                {
                    NombreCompleto = NombreCompleto.Trim(),
                    Correo = Correo.Trim(),
                    Password = Password,
                    Rol = RolSeleccionado!
                });
            }

            await MostrarExitoAsync(EsEdicion ? "Usuario actualizado." : "Usuario creado.");
            await Shell.Current.GoToAsync("..");
        });
    }

    [RelayCommand]
    private async Task CancelarAsync() => await Shell.Current.GoToAsync("..");
}
