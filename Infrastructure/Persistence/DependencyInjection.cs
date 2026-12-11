using Core.Application.Configuration;
using Core.Application.Persistence;
using Core.Application.Security;
using Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Registra EF Core 10 sobre PostgreSQL 15 y los repositorios específicos
        /// que implementan las fronteras de Core.Application (DIP).
        /// El DbContext se registra como Scoped, el ciclo de vida correcto por petición HTTP.
        /// </summary>
        public static IServiceCollection AddPersistence(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Falta la cadena de conexión 'DefaultConnection'.");

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseNpgsql(connectionString);
            });

            // Fronteras de Core.Application resueltas sobre el mismo DbContext
            // Scoped: una sola unidad de trabajo por petición HTTP.
            services.AddScoped<IRutaRepository, RutaRepository>();
            services.AddScoped<IIncidenciaRepository, IncidenciaRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<ICatalogoRepository, CatalogoRepository>();
            services.AddScoped<IAuditoriaRepository, AuditoriaRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        /// <summary>
        /// Servicios de infraestructura: emisión de JWT (HS256) leída de JwtSettings.
        /// </summary>
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

            return services;
        }
    }
}
