using Microsoft.EntityFrameworkCore;
using SalonBelleza.Logica.Exceptions;

namespace SalonBelleza.Api.Infrastructure;

// Atrapa TODAS las excepciones de la API y las convierte en una respuesta JSON
// con el código HTTP correcto. Así los controllers no necesitan try/catch.
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (NotFoundException ex)
        {
            await EscribirRespuestaAsync(context, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (BusinessException ex)
        {
            await EscribirRespuestaAsync(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al guardar en la base de datos");
            await EscribirRespuestaAsync(context, StatusCodes.Status400BadRequest,
                "No se pudo guardar: los datos violan una restricción de la base de datos.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado");

            // En desarrollo mostramos el detalle para depurar; en producción no
            var mensaje = _env.IsDevelopment()
                ? ex.Message
                : "Ocurrió un error interno en el servidor.";

            await EscribirRespuestaAsync(context, StatusCodes.Status500InternalServerError, mensaje);
        }
    }

    private static async Task EscribirRespuestaAsync(HttpContext context, int statusCode, string mensaje)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            status = statusCode,
            mensaje
        });
    }
}
