using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using EventosCostaRica.Application.Mapping;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Infrastructure.Data;
using EventosCostaRica.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var conexion = new SqliteConnectionStringBuilder(builder.Configuration.GetConnectionString("DefaultConnection"));
conexion.DataSource = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, conexion.DataSource));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(conexion.ConnectionString));

builder.Services.AddScoped<IRolRepository, RolRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IEventoRepository, EventoRepository>();
builder.Services.AddScoped<IBoletoRepository, BoletoRepository>();
builder.Services.AddScoped<IUsuarioServicio, UsuarioServicio>();
builder.Services.AddScoped<IEventoServicio, EventoServicio>();
builder.Services.AddScoped<IBoletoServicio, BoletoServicio>();
builder.Services.AddScoped<IReporteServicio, ReporteServicio>();
builder.Services.AddAutoMapper(cfg => { }, typeof(MapeoClases));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie();
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
