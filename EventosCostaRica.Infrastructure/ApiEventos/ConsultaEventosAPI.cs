using System.Net.Http.Json;

namespace EventosCostaRica.Infrastructure.ApiEventos;

public class ConsultaEventosAPI : IConsultaEventosAPI
{
    private readonly HttpClient _httpClient;

    public ConsultaEventosAPI(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<EventoConsultaResult>> ObtenerProximosAsync(CancellationToken cancellationToken = default)
    {
        var eventos = await _httpClient.GetFromJsonAsync<List<EventoConsultaResult>>("api/consulta/eventos/proximos", cancellationToken);
        return eventos ?? new List<EventoConsultaResult>();
    }
}
