using SalonBellaza.App.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Services
{
    public class SesionService
    {
        public Usuario? UsuarioActual { get; private set; }

        public bool EsAdmin => UsuarioActual?.Rol == "Admin";

        public void IniciarSesion(Usuario usuario)
        {
            UsuarioActual = usuario;
        }

        public void CerrarSesion()
        {
            UsuarioActual = null;
        }
    }
}
