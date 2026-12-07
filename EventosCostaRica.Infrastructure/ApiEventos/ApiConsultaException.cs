namespace EventosCostaRica.Infrastructure.ApiEventos;

public class ApiConsultaException : Exception
{
    public ApiConsultaException(string mensaje, Exception excepcionInterna) : base(mensaje, excepcionInterna)
    {
    }
}
