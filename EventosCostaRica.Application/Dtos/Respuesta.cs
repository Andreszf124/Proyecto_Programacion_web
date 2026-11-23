namespace EventosCostaRica.Application.Dtos
{
    // Patron Result: todos los servicios responden con la misma estructura
    public class Respuesta<T>
    {
        public bool EsCorrecto { get; set; }

        public string Mensaje { get; set; } = string.Empty;

        public int Codigo { get; set; }

        public T? Dato { get; set; }

        public Respuesta()
        {
            EsCorrecto = true;
            Mensaje = "Operación realizada correctamente.";
            Codigo = 200;
        }

        public static Respuesta<T> Error(string mensaje, int codigo)
        {
            return new Respuesta<T> { EsCorrecto = false, Mensaje = mensaje, Codigo = codigo };
        }
    }
}
