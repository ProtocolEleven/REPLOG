using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RepLog.Application.Auth;
using RepLog.Infrastructure.Auth;
using RepLog.Infrastructure.Persistence;
using RepLog.Infrastructure.Persistence.Repositories;

namespace RepLog.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString, JwtOptions jwtoptions)
        {
            services.AddDbContext<RepLogDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddScoped<AuthService>();
            services.AddSingleton(jwtoptions);
            services.AddSingleton<ITokenService, JwtTokenService>();

            return services;
        }
    }
}
