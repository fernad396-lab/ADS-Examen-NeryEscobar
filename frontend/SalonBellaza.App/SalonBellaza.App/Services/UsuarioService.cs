using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly ApiService _api;

        public UsuarioService(ApiService api)
        {
            _api = api;
        }

        public Task<Usuario> LoginAsync(LoginRequest request)
        {
            return _api.PostAsync<Usuario>("api/usuarios/login", request);
        }
    }
}
