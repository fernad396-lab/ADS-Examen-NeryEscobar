using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonBelleza.Logica.Exceptions;

namespace SalonBelleza.Api.Controllers
{
    // Base de todos los controllers: atrapa las excepciones de negocio dentro del propio
    // controller y las devuelve como { status, mensaje } (el mismo formato del ExceptionMiddleware).
    // Así una regla de negocio (nombre repetido, fuera de horario, etc.) llega a la app como un
    // mensaje y Visual Studio no se detiene con "Excepción no controlada por el usuario".
    // El ExceptionMiddleware sigue atrapando cualquier otro error inesperado.
    public abstract class ApiControllerBase : ControllerBase
    {
        protected async Task<IActionResult> EjecutarAsync(Func<Task<IActionResult>> accion)
        {
            try
            {
                return await accion();
            }
            catch (Exception ex) when (EsErrorControlado(ex))
            {
                return Error(ex);
            }
        }

        protected async Task<ActionResult<T>> EjecutarAsync<T>(Func<Task<ActionResult<T>>> accion)
        {
            try
            {
                return await accion();
            }
            catch (Exception ex) when (EsErrorControlado(ex))
            {
                return Error(ex);
            }
        }

        private static bool EsErrorControlado(Exception ex) =>
            ex is NotFoundException or BusinessException or DbUpdateException;

        private ObjectResult Error(Exception ex)
        {
            var (status, mensaje) = ex switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, ex.Message),
                BusinessException => (StatusCodes.Status400BadRequest, ex.Message),
                _ => (StatusCodes.Status400BadRequest, "No se pudo guardar: los datos violan una restricción de la base de datos.")
            };

            return StatusCode(status, new { status, mensaje });
        }
    }
}
