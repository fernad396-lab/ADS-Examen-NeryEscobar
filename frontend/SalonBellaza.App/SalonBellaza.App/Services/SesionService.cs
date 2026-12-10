using SalonBellaza.App.Models;

namespace SalonBellaza.App.Services
{
    // Guarda el usuario que inició sesión (sin JWT por ahora)
    public class SesionService
    {
        public Usuario? UsuarioActual { get; private set; }

        public bool HaySesion => UsuarioActual is not null;
        public bool EsAdmin => UsuarioActual?.Rol == Roles.Admin;

        // Secciones del menú a las que entra un Recepcionista
        public static readonly string[] RutasRecepcionista = { "inicio", "citas", "pagos", "clientes" };

        public bool PuedeEntrarA(string ruta) => EsAdmin || RutasRecepcionista.Contains(ruta);

        public event EventHandler? SesionCambiada;

        public void IniciarSesion(Usuario usuario)
        {
            UsuarioActual = usuario;
            SesionCambiada?.Invoke(this, EventArgs.Empty);
        }

        public void CerrarSesion()
        {
            UsuarioActual = null;
            SesionCambiada?.Invoke(this, EventArgs.Empty);
        }
    }
}
