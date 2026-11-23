using System.Globalization;
using System.Security.Claims;

namespace EventosCostaRica.Helpers
{
    public static class Formato
    {
        private static readonly CultureInfo CulturaCostaRica = new CultureInfo("es-CR");

        public static string Colones(decimal monto)
        {
            return "₡" + monto.ToString("N0", CulturaCostaRica);
        }

        public static string FechaLarga(DateTime fecha)
        {
            var texto = fecha.ToString("dddd d 'de' MMMM 'de' yyyy", CulturaCostaRica);
            return char.ToUpper(texto[0]) + texto.Substring(1);
        }

        public static string Hora(DateTime fecha)
        {
            return fecha.ToString("h:mm tt", CulturaCostaRica);
        }

        public static string MesCorto(DateTime fecha)
        {
            return fecha.ToString("MMM", CulturaCostaRica).TrimEnd('.');
        }

        public static int ObtenerIdUsuario(this ClaimsPrincipal usuario)
        {
            return int.TryParse(usuario.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
        }
    }
}
