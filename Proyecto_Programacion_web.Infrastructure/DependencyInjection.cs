using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Proyecto_Programacion_web.Application.Interfaces;
using Proyecto_Programacion_web.Application.Services;
using Proyecto_Programacion_web.Domain.Entities;
using Proyecto_Programacion_web.Infrastructure.Data;
using Proyecto_Programacion_web.Infrastructure.Repositories;
using Proyecto_Programacion_web.Infrastructure.Services;

namespace Proyecto_Programacion_web.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddGymInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<GymDbContext>(options => options.UseSqlServer(
            configuration.GetConnectionString("GymDb"),
            sqlOptions => sqlOptions.EnableRetryOnFailure()));
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IGymDashboardService, GymDashboardService>();
        services.AddScoped<IGymValidationService, GymValidationService>();
        return services;
    }
}
