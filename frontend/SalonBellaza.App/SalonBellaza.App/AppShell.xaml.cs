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

        // Rutas de páginas que NO están en el menú (se abren con GoToAsync)
        Routing.RegisterRoute("clienteform", typeof(ClienteFormPage));
    }

    private async void OnCerrarSesionClicked(object? sender, EventArgs e)
    {
        _sesion.CerrarSesion();
        FlyoutIsPresented = false;
        await GoToAsync("//login");
    }
}
