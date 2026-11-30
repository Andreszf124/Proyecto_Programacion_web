EVENTOS COSTA RICA - Proyecto Final SC-701 Programacion Avanzada en Web

1. Integrantes del grupo
   - (completar)
   - (completar)
   - (completar)
   - (completar)

2. Repositorio
   https://github.com/Andreszf124/Proyecto_Programacion_web

3. Especificacion basica del proyecto

   a. Arquitectura (solucion EventosCostaRica.slnx, .NET 10, arquitectura por capas)
      - EventosCostaRica.Domain: entidades (Rol, Usuario, Evento, Boleto) y sus reglas de negocio.
      - EventosCostaRica.Infrastructure: ApplicationDbContext (EF Core con Fluent API), repositorio generico
        y repositorios especificos, base de datos SQLite (EventosCostaRica.db) y su script (Scripts/EventosCostaRica.sql).
      - EventosCostaRica.Application: DTOs, mapeo con AutoMapper y servicios con la logica de la aplicacion.
      - EventosCostaRica: aplicacion web ASP.NET Core MVC (controladores, vistas Razor, middleware, wwwroot).
      - EventosCostaRica.test: pruebas unitarias con xUnit y Moq.

   b. Paquetes NuGet
      - Microsoft.EntityFrameworkCore 10.0.12
      - Microsoft.EntityFrameworkCore.Sqlite 10.0.12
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
      - Patrones: Repository generico, Inyeccion de dependencias (Scoped), Result (clase Respuesta<T>),
        DTO, Mapper (AutoMapper), Middleware para manejo global de excepciones, MVC.

4. Como ejecutar
   1) Ejecutar el proyecto EventosCostaRica. La base de datos SQLite ya viene con datos de ejemplo en
      EventosCostaRica.Infrastructure/EventosCostaRica.db, no hace falta instalar SQL Server.
   2) Para dejar la base como al inicio se puede ejecutar el script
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
