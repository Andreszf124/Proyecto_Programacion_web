using System.Net;

namespace EventosCostaRica.Middleware
{
    public record ExceptionResponse(HttpStatusCode StatusCode, string Description);
}
