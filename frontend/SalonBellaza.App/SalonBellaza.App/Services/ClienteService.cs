using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Services
{
    public class ClienteService : IClienteService
    {
        private const string Url = "api/clientes";
        private readonly ApiService _api;

        public ClienteService(ApiService api)
        {
            _api = api;
        }

        public Task<List<Cliente>> GetAllAsync(string? nombre, string? telefono)
        {
         
            var filtros = new List<string>();

            if (!string.IsNullOrWhiteSpace(nombre))
                filtros.Add($"nombre={Uri.EscapeDataString(nombre)}");

            if (!string.IsNullOrWhiteSpace(telefono))
                filtros.Add($"telefono={Uri.EscapeDataString(telefono)}");

            var url = filtros.Count > 0 ? $"{Url}?{string.Join("&", filtros)}" : Url;

            return _api.GetAsync<List<Cliente>>(url);
        }

        public Task<Cliente> GetByIdAsync(int id)
        {
            return _api.GetAsync<Cliente>($"{Url}/{id}");
        }

        public Task<Cliente> CreateAsync(ClienteRequest request)
        {
            return _api.PostAsync<Cliente>(Url, request);
        }

        public Task UpdateAsync(int id, ClienteRequest request)
        {
            return _api.PutAsync($"{Url}/{id}", request);
        }

        public Task DeleteAsync(int id)
        {
            return _api.DeleteAsync($"{Url}/{id}");
        }
    }
}
