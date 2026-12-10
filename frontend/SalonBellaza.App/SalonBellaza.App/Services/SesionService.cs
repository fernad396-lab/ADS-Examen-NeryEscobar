using SalonBellaza.App.Models;

namespace SalonBellaza.App.Services
{
    // Guarda el usuario que inició sesión (sin JWT por ahora)
    public class SesionService
    {
        public Usuario? UsuarioActual { get; private set; }

        public bool HaySesion => UsuarioActual is not null;
        public bool EsAdmin => UsuarioActual?.Rol == Roles.Admin;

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
