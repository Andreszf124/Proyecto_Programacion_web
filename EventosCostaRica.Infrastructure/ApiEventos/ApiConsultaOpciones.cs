namespace EventosCostaRica.Infrastructure.ApiEventos;

public class ApiConsultaOpciones
{
    public const string Seccion = "ApiConsulta";

    public string BaseUrl { get; set; } = string.Empty;

    public int Timeout { get; set; } = 2;
}
