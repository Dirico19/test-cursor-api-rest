using Dirico.Planner.Application.Abstractions;
using Dirico.Planner.Domain.Repositories;
using Dirico.Planner.Infrastructure.Persistence;
using Dirico.Planner.Infrastructure.Persistence.Repositories;
using Dirico.Planner.Infrastructure.Settings;
using Dirico.Planner.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Dirico.Planner.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        var assembly = typeof(DependencyInjection).Assembly;

        services.Scan(scan => scan
            .FromAssemblies(assembly)
            .AddClasses(classes => classes.InNamespaces("Dirico.Planner.Infrastructure.Persistence.Repositories"))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        services.AddScoped<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<JwtSettings>>().Value);
        services.AddSingleton<ITokenSettings>(resolver => resolver.GetRequiredService<IOptions<JwtSettings>>().Value);

        services.Configure<AdminUserSettings>(configuration.GetSection("AdminUser"));
        services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<AdminUserSettings>>().Value);

        return services;
    }
}
