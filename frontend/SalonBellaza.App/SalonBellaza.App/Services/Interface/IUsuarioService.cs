using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Services.Interface
{
    public interface IUsuarioService
    {
        Task<Usuario> LoginAsync(LoginRequest request);
    }
}
