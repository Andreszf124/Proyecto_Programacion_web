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
        try
        {
            var eventos = await _httpClient.GetFromJsonAsync<List<EventoConsultaResult>>("api/consulta/eventos/proximos", cancellationToken);
            return eventos ?? new List<EventoConsultaResult>();
        }
        catch (HttpRequestException ex)
        {
            throw new ApiConsultaException("No se pudo conectar con la API de consulta de eventos.", ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ApiConsultaException("La API de consulta de eventos no respondió a tiempo.", ex);
        }
    }
}
