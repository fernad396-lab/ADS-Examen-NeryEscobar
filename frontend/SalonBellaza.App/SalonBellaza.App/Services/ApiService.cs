using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace SalonBellaza.App.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;

        public ApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<T> GetAsync<T>(string url)
        {
            var respuesta = await _http.GetAsync(url);
            await ValidarRespuestaAsync(respuesta);
            return (await respuesta.Content.ReadFromJsonAsync<T>())!;
        }

        public async Task<T> PostAsync<T>(string url, object body)
        {
            var respuesta = await _http.PostAsJsonAsync(url, body);
            await ValidarRespuestaAsync(respuesta);
            return (await respuesta.Content.ReadFromJsonAsync<T>())!;
        }

        public async Task PutAsync(string url, object body)
        {
            var respuesta = await _http.PutAsJsonAsync(url, body);
            await ValidarRespuestaAsync(respuesta);
        }

        public async Task<T> PutAsync<T>(string url, object body)
        {
            var respuesta = await _http.PutAsJsonAsync(url, body);
            await ValidarRespuestaAsync(respuesta);
            return (await respuesta.Content.ReadFromJsonAsync<T>())!;
        }

        public async Task PatchAsync(string url)
        {
            var respuesta = await _http.PatchAsync(url, null);
            await ValidarRespuestaAsync(respuesta);
        }

        public async Task DeleteAsync(string url)
        {
            var respuesta = await _http.DeleteAsync(url);
            await ValidarRespuestaAsync(respuesta);
        }

        // Si la API respondió con error, saca el mensaje y lanza ApiException
        private static async Task ValidarRespuestaAsync(HttpResponseMessage respuesta)
        {
            if (respuesta.IsSuccessStatusCode)
                return;

            var codigo = (int)respuesta.StatusCode;
            var contenido = await respuesta.Content.ReadAsStringAsync();
            var mensaje = $"Error {codigo} al comunicarse con la API.";

            try
            {
                using var json = JsonDocument.Parse(contenido);
                var raiz = json.RootElement;

                // 1. Errores de nuestro middleware: { "status": 400, "mensaje": "..." }
                if (raiz.TryGetProperty("mensaje", out var msg))
                {
                    mensaje = msg.GetString() ?? mensaje;
                }
                // 2. Errores de validación de [ApiController]: { "errors": { "Nombre": ["..."] } }
                else if (raiz.TryGetProperty("errors", out var errores))
                {
                    var lista = new List<string>();
                    foreach (var campo in errores.EnumerateObject())
                        foreach (var error in campo.Value.EnumerateArray())
                            lista.Add(error.GetString() ?? string.Empty);

                    if (lista.Count > 0)
                        mensaje = string.Join("\n", lista);
                }
            }
            catch (JsonException)
            {
                // La respuesta no era JSON: se queda el mensaje genérico
            }

            throw new ApiException(codigo, mensaje);
        }
    }
}
