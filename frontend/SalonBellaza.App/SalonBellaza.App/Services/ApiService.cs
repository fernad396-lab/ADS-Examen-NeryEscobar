using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;

namespace SalonBellaza.App.Services
{
    // Cliente HTTP base: todos los servicios pasan por aquí y los errores se convierten en ApiException
    public class ApiService
    {
        private static readonly JsonSerializerOptions Json = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        private readonly HttpClient _http;

        public ApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<T> GetAsync<T>(string url)
        {
            var respuesta = await _http.GetAsync(url);
            await ValidarRespuestaAsync(respuesta);
            return await LeerAsync<T>(respuesta);
        }

        public async Task<T> PostAsync<T>(string url, object body)
        {
            var respuesta = await _http.PostAsJsonAsync(url, body, Json);
            await ValidarRespuestaAsync(respuesta);
            return await LeerAsync<T>(respuesta);
        }

        public async Task PutAsync(string url, object body)
        {
            var respuesta = await _http.PutAsJsonAsync(url, body, Json);
            await ValidarRespuestaAsync(respuesta);
        }

        public async Task<T> PutAsync<T>(string url, object body)
        {
            var respuesta = await _http.PutAsJsonAsync(url, body, Json);
            await ValidarRespuestaAsync(respuesta);
            return await LeerAsync<T>(respuesta);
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

        // Construye "url?clave=valor&..." omitiendo los filtros vacíos
        public static string ConFiltros(string url, params (string Clave, object? Valor)[] filtros)
        {
            var partes = new List<string>();

            foreach (var (clave, valor) in filtros)
            {
                var texto = valor switch
                {
                    null => null,
                    DateOnly fecha => fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    string s when string.IsNullOrWhiteSpace(s) => null,
                    string s => s.Trim(),
                    IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
                    _ => valor.ToString()
                };

                if (!string.IsNullOrEmpty(texto))
                    partes.Add($"{clave}={Uri.EscapeDataString(texto)}");
            }

            return partes.Count > 0 ? $"{url}?{string.Join("&", partes)}" : url;
        }

        private static async Task<T> LeerAsync<T>(HttpResponseMessage respuesta)
        {
            var resultado = await respuesta.Content.ReadFromJsonAsync<T>(Json);
            return resultado ?? throw new ApiException((int)respuesta.StatusCode, "La API respondió sin datos.");
        }

        // Si la API respondió con error, saca el mensaje y lanza ApiException
        private static async Task ValidarRespuestaAsync(HttpResponseMessage respuesta)
        {
            if (respuesta.IsSuccessStatusCode)
                return;

            var codigo = (int)respuesta.StatusCode;
            var contenido = await respuesta.Content.ReadAsStringAsync();
            var mensaje = codigo switch
            {
                404 => "El recurso solicitado no existe.",
                >= 500 => "Ocurrió un error interno en el servidor.",
                _ => $"Error {codigo} al comunicarse con la API."
            };

            try
            {
                using var json = JsonDocument.Parse(contenido);
                var raiz = json.RootElement;

                // 1. Errores de nuestro ExceptionMiddleware: { "status": 400, "mensaje": "..." }
                if (raiz.TryGetProperty("mensaje", out var msg) && msg.ValueKind == JsonValueKind.String)
                {
                    mensaje = msg.GetString() ?? mensaje;
                }
                // 2. Errores de validación de [ApiController]: { "errors": { "Nombre": ["..."] } }
                else if (raiz.TryGetProperty("errors", out var errores) && errores.ValueKind == JsonValueKind.Object)
                {
                    var lista = new List<string>();
                    foreach (var campo in errores.EnumerateObject())
                    {
                        if (campo.Value.ValueKind != JsonValueKind.Array)
                            continue;

                        foreach (var error in campo.Value.EnumerateArray())
                            lista.Add("• " + (error.GetString() ?? string.Empty));
                    }

                    if (lista.Count > 0)
                        mensaje = string.Join("\n", lista);
                }
                // 3. ProblemDetails genérico: { "title": "..." }
                else if (raiz.TryGetProperty("title", out var titulo) && titulo.ValueKind == JsonValueKind.String)
                {
                    mensaje = titulo.GetString() ?? mensaje;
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
