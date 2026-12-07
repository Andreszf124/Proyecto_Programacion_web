namespace EventosCostaRica.Application.Services
{
    public class RelojSistema : IReloj
    {
        public DateTime Ahora => DateTime.Now;
    }
}
