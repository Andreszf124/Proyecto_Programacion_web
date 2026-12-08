EVENTOS COSTA RICA - Proyecto Final SC-701 Programacion Avanzada en Web

1. Integrantes del grupo
   - Jose Andres Sandoval Diaz
   - Andres Zuniga Fallas
   - André Ramirez Andrade
   - Fabian Alberto Araya Ballestero

2. Repositorio
   https://github.com/Andreszf124/Proyecto_Programacion_web

3. Especificacion basica del proyecto

   a. Arquitectura (solucion EventosCostaRica.slnx, .NET 10, arquitectura por capas)
      - EventosCostaRica.Domain: entidades (Rol, Usuario, Evento, Boleto) y sus reglas de negocio.
      - EventosCostaRica.Infrastructure: ApplicationDbContext (EF Core con Fluent API), repositorio generico
        y repositorios especificos, base de datos SQLite (EventosCostaRica.db) y su script (Scripts/EventosCostaRica.sql),
        cliente HTTP que consume la API de consulta (ApiEventos/ConsultaEventosAPI), configurado con
        ApiConsultaOpciones y con su propia excepcion (ApiConsultaException).
      - EventosCostaRica.Application: DTOs, mapeo con AutoMapper, servicios con la logica de la aplicacion
        y validacion personalizada (Validaciones/ContrasenaSeguraAttribute).
      - EventosCostaRica: aplicacion web ASP.NET Core MVC (controladores, vistas Razor, middleware, wwwroot).
        La pagina de inicio obtiene los proximos eventos desde EventosCostaRica.ApiConsulta con HttpClient;
        si la API no esta en ejecucion los lee directamente de la base de datos.
      - EventosCostaRica.ApiConsulta: Minimal API de solo lectura (http://localhost:5091), endpoints en
        Endpoints/ConsultaEventosEndpoints.cs: GET api/consulta/eventos/proximos, GET api/consulta/eventos/{id}
        y POST api/consulta/eventos/buscar (filtra por nombre o lugar, fechas y disponibilidad).
        Documentacion OpenAPI en http://localhost:5091/scalar/v1 y http://localhost:5091/swagger.
      - EventosCostaRica.Api: API REST (http://localhost:5117) con inicio de sesion por cookie.
        GET api/eventos, GET api/eventos/{id}, GET api/boletos/evento/{id}/ocupados (publicos),
        POST api/cuenta/login, POST api/cuenta/logout, POST api/boletos (usuario con sesion),
        POST/PUT/DELETE api/eventos (solo administrador). Ejemplos en EventosCostaRica.Api.http.
        Documentacion OpenAPI en http://localhost:5117/scalar/v1 y http://localhost:5117/swagger.
      - EventosCostaRica.test: pruebas unitarias con xUnit y Moq.

   b. Paquetes NuGet
      - Microsoft.EntityFrameworkCore 10.0.12
      - Microsoft.EntityFrameworkCore.Sqlite 10.0.12
      - Microsoft.AspNetCore.OpenApi 10.0.12, Scalar.AspNetCore 2.19.0 y Swashbuckle.AspNetCore.SwaggerUI 11.0.1
        (documentacion de las APIs)
      - Microsoft.EntityFrameworkCore.Design / Tools 10.0.12
      - AutoMapper 16.3.0
      - BCrypt.Net-Next 4.2.0 (cifrado de contrasenas)
      - xunit, xunit.runner.visualstudio, Moq, Microsoft.NET.Test.Sdk, coverlet.collector (pruebas)
      Librerias de front-end: Bootstrap 5, jQuery, jQuery Validation, DataTables, SweetAlert2, Bootstrap Icons.

   c. Principios SOLID y patrones de diseno
      - S (Responsabilidad unica): controladores solo coordinan HTTP, servicios aplican reglas, repositorios acceden a datos.
      - O (Abierto/cerrado): Repository<T> se extiende en cada repositorio sobrescribiendo Consulta() sin modificar la base.
      - L (Sustitucion de Liskov): cualquier repositorio especifico puede usarse donde se espera IRepository<T>.
      - I (Segregacion de interfaces): una interfaz por repositorio y por servicio (IEventoRepository, IBoletoServicio, etc.).
      - D (Inversion de dependencias): los servicios y controladores dependen de interfaces inyectadas en Program.cs.
      - Patrones: Repository generico, Inyeccion de dependencias, Result (clase Respuesta<T>),
        DTO, Mapper (AutoMapper), Options (IOptions<ApiConsultaOpciones>), Middleware para manejo global
        de excepciones, MVC.
      - Ciclos de vida: Scoped para repositorios y servicios (un DbContext por peticion), Singleton para
        IReloj (una sola instancia sin estado) y Transient para IGeneradorCsv (una instancia nueva cada vez).
        IReloj permite fijar la hora en las pruebas unitarias.

4. Como ejecutar
   1) En Visual Studio escoger el perfil de inicio "Web y APIs" (junto al boton de ejecutar), que levanta
      la aplicacion web y las dos APIs. Tambien se puede ejecutar solo el proyecto EventosCostaRica.
      La base de datos SQLite ya viene con datos de ejemplo en EventosCostaRica.Infrastructure/EventosCostaRica.db,
      no hace falta instalar SQL Server.
   2) No subir al repositorio los cambios que se hagan al archivo .db mientras se prueba la aplicacion.
   3) Para dejar la base como al inicio se puede ejecutar el script
      EventosCostaRica.Infrastructure/Scripts/EventosCostaRica.sql sobre ese archivo (por ejemplo con DB Browser for SQLite).

   Usuarios de prueba:
   - Administrador: admin@eventoscr.com / Admin1234
   - Cliente:       cliente@eventoscr.com / Cliente1234

5. Modulos
   - Log In y registro de clientes.
   - Administracion de usuarios (solo administrador): crear, actualizar, eliminar y mostrar.
   - Administracion de eventos (solo administrador): crear, actualizar, eliminar y mostrar.
   - Pagina de inicio: lista de proximos eventos.
   - Detalle de evento: fecha, lugar, banner y si esta vendido.
   - Compra de boletos: mapa de 10 filas x 10 asientos (100 personas), sin pago en linea.
   - Mis boletos: evento, fecha y asientos comprados.
   - Reportes (submenu): ventas por evento y descarga en CSV.

6. Temas del curso y donde se aplican
   - Validaciones del modelo y validacion personalizada: DTOs de Application y [ContrasenaSegura] en RegistroDto.
   - Bind y BindNever: [Bind] en EventoController.CrearEvento y [BindNever] en EventoDto.BoletosVendidos y Capacidad.
   - Vistas: dos layouts, vistas parciales (tambien anidadas y con ViewData), ViewData, ViewBag, @functions y Tag Helpers.
   - View Injection: @inject IReloj en Views/Evento/Detalle.cshtml.
   - FromServices: BoletoController.Comprar y los endpoints de la Minimal API.
   - Transient, Scoped y Singleton: Program.cs de cada proyecto.
   - Excepciones: middleware global y excepcion personalizada ApiConsultaException.
   - IConfiguration, configuracion con JSON y configuracion como servicio: appsettings.json, ApiConsultaOpciones.
   - ContentResult, JsonResult, IActionResult y redirecciones: ReporteController.ExportarCsv y los demas controladores.
   - Entity Framework Core: DbContext, DbSet, cadena de conexion, Fluent API, relaciones y CRUD.
   - Minimal API con GET y POST, controladores asincronos, pruebas unitarias y generacion de CSV.
   - Vista de listas con busqueda y orden: DataTables en administracion de eventos y usuarios.
   - No se usan migraciones ni procedimientos almacenados: la base se crea con el script SQL y SQLite no
     tiene procedimientos almacenados.
