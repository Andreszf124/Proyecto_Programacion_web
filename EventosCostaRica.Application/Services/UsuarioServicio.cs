using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Validaciones;
using EventosCostaRica.Domain;
using EventosCostaRica.Infrastructure.Repository;

namespace EventosCostaRica.Application.Services
{
    public class UsuarioServicio : IUsuarioServicio
    {
        private const string MensajeContrasenaInsegura = ContrasenaSeguraAttribute.Mensaje;

        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IRolRepository _rolRepository;
        private readonly AutoMapper.IMapper _mapper;

        public UsuarioServicio(IUsuarioRepository usuarioRepository, IRolRepository rolRepository, AutoMapper.IMapper mapper)
        {
            _usuarioRepository = usuarioRepository;
            _rolRepository = rolRepository;
            _mapper = mapper;
        }

        public async Task<List<UsuarioDto>> ObtenerUsuariosAsync(CancellationToken cancellationToken = default)
        {
            var usuarios = await _usuarioRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<List<UsuarioDto>>(usuarios);
        }

        public async Task<UsuarioDto?> ObtenerUsuarioPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id, cancellationToken);
            return _mapper.Map<UsuarioDto?>(usuario);
        }

        public async Task<List<RolDto>> ObtenerRolesAsync(CancellationToken cancellationToken = default)
        {
            var roles = await _rolRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<List<RolDto>>(roles);
        }

        public async Task<Respuesta<UsuarioDto>> IniciarSesionAsync(LoginDto login, CancellationToken cancellationToken = default)
        {
            var usuario = await _usuarioRepository.ObtenerPorCorreoAsync(NormalizarCorreo(login.Correo), cancellationToken);

            if (usuario is null || !BCrypt.Net.BCrypt.Verify(login.Contrasena, usuario.Contrasena))
            {
                return Respuesta<UsuarioDto>.Error("El correo o la contraseña no son correctos.", 401);
            }

            return new Respuesta<UsuarioDto>
            {
                Mensaje = "Bienvenido.",
                Dato = _mapper.Map<UsuarioDto>(usuario)
            };
        }

        public async Task<Respuesta<UsuarioDto>> RegistrarClienteAsync(RegistroDto registro, CancellationToken cancellationToken = default)
        {
            var rolCliente = await _rolRepository.ObtenerPorNombreAsync(Rol.Cliente, cancellationToken);

            if (rolCliente is null)
            {
                return Respuesta<UsuarioDto>.Error("No existe el rol de cliente.", 500);
            }

            var usuario = new UsuarioDto
            {
                Nombre = registro.Nombre,
                Correo = registro.Correo,
                Contrasena = registro.Contrasena,
                Fkrol = rolCliente.Id
            };

            return await CrearUsuarioAsync(usuario, cancellationToken);
        }

        public async Task<Respuesta<UsuarioDto>> CrearUsuarioAsync(UsuarioDto usuario, CancellationToken cancellationToken = default)
        {
            if (!Usuario.ValidarReglaNegocioContrasenaSegura(usuario.Contrasena ?? string.Empty))
            {
                return Respuesta<UsuarioDto>.Error(MensajeContrasenaInsegura, 400);
            }

            var mensajeError = await ValidarUsuarioAsync(usuario, cancellationToken);
            if (mensajeError != string.Empty)
            {
                return Respuesta<UsuarioDto>.Error(mensajeError, 400);
            }

            var usuarioEntity = _mapper.Map<Usuario>(usuario);
            usuarioEntity.Contrasena = BCrypt.Net.BCrypt.HashPassword(usuario.Contrasena);

            if (!await _usuarioRepository.CreateAsync(usuarioEntity, cancellationToken))
            {
                return Respuesta<UsuarioDto>.Error("No se pudo crear el usuario.", 500);
            }

            return new Respuesta<UsuarioDto>
            {
                Mensaje = "Usuario creado correctamente.",
                Dato = _mapper.Map<UsuarioDto>(usuarioEntity)
            };
        }

        public async Task<Respuesta<UsuarioDto>> ActualizarUsuarioAsync(UsuarioDto usuario, CancellationToken cancellationToken = default)
        {
            var usuarioExistente = await _usuarioRepository.GetByIdAsync(usuario.Id, cancellationToken);

            if (usuarioExistente is null)
            {
                return Respuesta<UsuarioDto>.Error("El usuario que intenta actualizar no existe.", 404);
            }

            var cambiaContrasena = !string.IsNullOrWhiteSpace(usuario.Contrasena);

            if (cambiaContrasena && !Usuario.ValidarReglaNegocioContrasenaSegura(usuario.Contrasena!))
            {
                return Respuesta<UsuarioDto>.Error(MensajeContrasenaInsegura, 400);
            }

            var mensajeError = await ValidarUsuarioAsync(usuario, cancellationToken);
            if (mensajeError != string.Empty)
            {
                return Respuesta<UsuarioDto>.Error(mensajeError, 400);
            }

            var usuarioEntity = _mapper.Map<Usuario>(usuario);
            usuarioEntity.Contrasena = cambiaContrasena
                ? BCrypt.Net.BCrypt.HashPassword(usuario.Contrasena)
                : usuarioExistente.Contrasena;

            if (!await _usuarioRepository.UpdateAsync(usuarioEntity, cancellationToken))
            {
                return Respuesta<UsuarioDto>.Error("No se pudo actualizar el usuario.", 500);
            }

            return new Respuesta<UsuarioDto>
            {
                Mensaje = "Usuario actualizado correctamente.",
                Dato = _mapper.Map<UsuarioDto>(usuarioEntity)
            };
        }

        public async Task<Respuesta<UsuarioDto>> EliminarUsuarioAsync(int id, int idUsuarioActual, CancellationToken cancellationToken = default)
        {
            if (id == idUsuarioActual)
            {
                return Respuesta<UsuarioDto>.Error("No puede eliminar su propio usuario.", 400);
            }

            if (await _usuarioRepository.TieneBoletosAsync(id, cancellationToken))
            {
                return Respuesta<UsuarioDto>.Error("No se puede eliminar un usuario que ya compró boletos.", 400);
            }

            if (!await _usuarioRepository.DeleteAsync(id, cancellationToken))
            {
                return Respuesta<UsuarioDto>.Error("El usuario que intenta eliminar no existe.", 404);
            }

            return new Respuesta<UsuarioDto> { Mensaje = "Usuario eliminado correctamente." };
        }

        private async Task<string> ValidarUsuarioAsync(UsuarioDto usuario, CancellationToken cancellationToken)
        {
            usuario.Nombre = usuario.Nombre.Trim();
            usuario.Correo = NormalizarCorreo(usuario.Correo);

            if (await _usuarioRepository.ExisteCorreoAsync(usuario.Correo, usuario.Id, cancellationToken))
            {
                return "Ya existe un usuario registrado con ese correo.";
            }

            if (await _rolRepository.GetByIdAsync(usuario.Fkrol ?? 0, cancellationToken) is null)
            {
                return "El rol seleccionado no existe.";
            }

            return string.Empty;
        }

        private static string NormalizarCorreo(string correo)
        {
            return correo.Trim().ToLower();
        }
    }
}
