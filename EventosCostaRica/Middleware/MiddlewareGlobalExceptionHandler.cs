using System.Net;
using Microsoft.EntityFrameworkCore;

namespace EventosCostaRica.Middleware
{
    public class MiddlewareGlobalExceptionHandler
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<MiddlewareGlobalExceptionHandler> _logger;

        public MiddlewareGlobalExceptionHandler(RequestDelegate next, ILogger<MiddlewareGlobalExceptionHandler> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error no controlado en {Ruta}", context.Request.Path);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            ExceptionResponse response = exception switch
            {
                KeyNotFoundException => new ExceptionResponse(HttpStatusCode.NotFound, "No se encontró el recurso solicitado."),
                UnauthorizedAccessException => new ExceptionResponse(HttpStatusCode.Unauthorized, "No tiene permisos para realizar esta acción."),
                DbUpdateException => new ExceptionResponse(HttpStatusCode.Conflict, "Los datos cambiaron mientras se guardaban. Actualice la página e intente de nuevo."),
                _ => new ExceptionResponse(HttpStatusCode.InternalServerError, "Ocurrió un error inesperado.")
            };

            // Las peticiones AJAX reciben JSON, las paginas normales se envian a la vista de error
            var esAjax = context.Request.Headers.XRequestedWith == "XMLHttpRequest";

            if (!esAjax)
            {
                context.Response.Redirect("/Home/Error");
                return;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)response.StatusCode;
            await context.Response.WriteAsJsonAsync(new
            {
                esCorrecto = false,
                codigo = (int)response.StatusCode,
                mensaje = response.Description
            });
        }
    }
}
