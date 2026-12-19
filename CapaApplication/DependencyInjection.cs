using CapaApplication.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CapaApplication;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Aquí registraremos los Services a medida que los creemos:
        services.AddScoped<AuthService>();
        services.AddScoped<PersonaService>();
        services.AddScoped<UsuarioService>();
        // services.AddScoped<UsuarioService>();

        return services;
    }
}
