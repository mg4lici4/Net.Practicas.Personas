using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Net.Practicas.Personas.Application.Interfaces.Repositories;
using Net.Practicas.Personas.Infraestructure.Persistence;
using Net.Practicas.Personas.Infraestructure.Repositories;

namespace Net.Practicas.Personas.Infraestructure
{
    public static class InfraestructureServiceRegistration
    {
        public static IServiceCollection AddInfraestructureServices(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<PersonaDBContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"), sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorNumbersToAdd: null);
            }));

            services.AddScoped<IPersonaRepository, PersonaRepository>();

            return services;
        }
    }
}
