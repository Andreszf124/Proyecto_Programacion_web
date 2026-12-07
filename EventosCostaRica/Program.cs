using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using EventosCostaRica.Application.Mapping;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Infrastructure.ApiEventos;
using EventosCostaRica.Infrastructure.Data;
using EventosCostaRica.Infrastructure.Repository;
using EventosCostaRica.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

// La ruta del archivo .db es relativa a la carpeta del proyecto web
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
builder.Services.AddScoped<IConsultaEventoServicio, ConsultaEventoServicio>();
builder.Services.AddSingleton<IReloj, RelojSistema>();
builder.Services.AddTransient<IGeneradorCsv, GeneradorCsv>();

builder.Services.Configure<ApiConsultaOpciones>(builder.Configuration.GetSection(ApiConsultaOpciones.Seccion));

builder.Services.AddHttpClient<IConsultaEventosAPI, ConsultaEventosAPI>((servicios, client) =>
{
    var opciones = servicios.GetRequiredService<IOptions<ApiConsultaOpciones>>().Value;
    client.BaseAddress = new Uri(opciones.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(opciones.Timeout);
});

builder.Services.AddAutoMapper(cfg => { }, typeof(MapeoClases));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(builder.Configuration.GetValue("Autenticacion:MinutosSesion", 120));
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseMiddleware<MiddlewareGlobalExceptionHandler>();
app.UseStatusCodePagesWithReExecute("/Home/Estado", "?codigo={0}");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
