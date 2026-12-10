using SalonBellaza.App.Models;
using SalonBellaza.App.Services;
using SalonBellaza.App.View;

namespace SalonBellaza.App;

public partial class AppShell : Shell
{
    private readonly SesionService _sesion;

    public AppShell(SesionService sesion)
    {
        InitializeComponent();
        _sesion = sesion;
        _sesion.SesionCambiada += (_, _) => ActualizarMenu();

        // Rutas de páginas que NO están en el menú (se abren con GoToAsync)
        Routing.RegisterRoute("registro", typeof(RegistroPage));
        Routing.RegisterRoute("clienteform", typeof(ClienteFormPage));
        Routing.RegisterRoute("empleadoform", typeof(EmpleadoFormPage));
        Routing.RegisterRoute("especialidadform", typeof(EspecialidadFormPage));
        Routing.RegisterRoute("categoriaform", typeof(CategoriaFormPage));
        Routing.RegisterRoute("servicioform", typeof(ServicioFormPage));
        Routing.RegisterRoute("horarioform", typeof(HorarioFormPage));
        Routing.RegisterRoute("citaform", typeof(CitaFormPage));
        Routing.RegisterRoute("citadetalle", typeof(CitaDetallePage));
        Routing.RegisterRoute("pagoform", typeof(PagoFormPage));
        Routing.RegisterRoute("usuarioform", typeof(UsuarioFormPage));

        ActualizarMenu();
    }

    // Refleja el usuario en sesión en el encabezado del menú.
    // Recepcionista: solo Inicio, Citas, Pagos y Clientes. Admin: todo el menú.
    private void ActualizarMenu()
    {
        var usuario = _sesion.UsuarioActual;

        LblUsuario.Text = usuario?.NombreCompleto ?? "Sin sesión";
        LblRol.Text = usuario is null ? string.Empty : $"{usuario.Rol} · {usuario.Correo}";
        LblIniciales.Text = usuario?.Iniciales ?? "?";
        var esAdmin = _sesion.EsAdmin;
        foreach (var item in new[] { ItemServicios, ItemCategorias, ItemEmpleados, ItemEspecialidades, ItemHorarios, ItemReportes, ItemUsuarios })
            item.IsVisible = esAdmin;
    }

    public async Task CerrarSesionAsync()
    {
        var confirmar = await DisplayAlertAsync("Cerrar sesión", "¿Deseas salir del sistema?", "Sí, salir", "Cancelar");
        if (!confirmar)
            return;

        _sesion.CerrarSesion();
        FlyoutIsPresented = false;
        await GoToAsync("//login");
    }

    private async void OnCerrarSesionClicked(object? sender, EventArgs e)
    {
        await CerrarSesionAsync();
    }
}
