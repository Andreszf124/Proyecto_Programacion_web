using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using EventosCostaRica.ApiConsulta.Endpoints;
using EventosCostaRica.Application.Mapping;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Infrastructure.Data;
using EventosCostaRica.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var conexion = new SqliteConnectionStringBuilder(builder.Configuration.GetConnectionString("DefaultConnection"));
conexion.DataSource = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, conexion.DataSource));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(conexion.ConnectionString));

builder.Services.AddScoped<IEventoRepository, EventoRepository>();
builder.Services.AddScoped<IEventoServicio, EventoServicio>();
builder.Services.AddSingleton<IReloj, RelojSistema>();
builder.Services.AddAutoMapper(cfg => { }, typeof(MapeoClases));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "EventosCostaRica.ApiConsulta v1"));
}

app.UseHttpsRedirection();

app.MapConsultaEventosEndpoints();

app.Run();
