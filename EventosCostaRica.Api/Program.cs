using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using EventosCostaRica.Application.Mapping;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Infrastructure.Data;
using EventosCostaRica.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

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
builder.Services.AddSingleton<IReloj, RelojSistema>();
builder.Services.AddAutoMapper(cfg => { }, typeof(MapeoClases));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "EventosCostaRica.Api";
        options.Cookie.HttpOnly = true;
    });
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "EventosCostaRica.Api v1"));
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
