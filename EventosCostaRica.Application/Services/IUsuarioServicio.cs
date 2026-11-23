using EventosCostaRica.Application.Dtos;

namespace EventosCostaRica.Application.Services
{
    public interface IUsuarioServicio
    {
        Task<List<UsuarioDto>> ObtenerUsuariosAsync(CancellationToken cancellationToken = default);
        Task<UsuarioDto?> ObtenerUsuarioPorIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<RolDto>> ObtenerRolesAsync(CancellationToken cancellationToken = default);
        Task<Respuesta<UsuarioDto>> IniciarSesionAsync(LoginDto login, CancellationToken cancellationToken = default);
        Task<Respuesta<UsuarioDto>> RegistrarClienteAsync(RegistroDto registro, CancellationToken cancellationToken = default);
        Task<Respuesta<UsuarioDto>> CrearUsuarioAsync(UsuarioDto usuario, CancellationToken cancellationToken = default);
        Task<Respuesta<UsuarioDto>> ActualizarUsuarioAsync(UsuarioDto usuario, CancellationToken cancellationToken = default);
        Task<Respuesta<UsuarioDto>> EliminarUsuarioAsync(int id, int idUsuarioActual, CancellationToken cancellationToken = default);
    }
}
