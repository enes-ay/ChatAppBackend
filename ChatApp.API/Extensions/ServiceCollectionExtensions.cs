using ChatApp.Application.Services;
using ChatApp.Infrastructure.Auth;
using ChatApp.Infrastructure.Persistence;
using ChatApp.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddChatAppServices(this IServiceCollection services, IConfiguration config)
        {
            // DbContext
            services.AddDbContext<AppDbContext>(opt =>
                opt.UseSqlServer(config.GetConnectionString("DefaultConnection")));

            // Jwt service (read secret from config)
            services.AddSingleton(new JwtTokenService(config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key missing")));

            // Repositories
            services.AddScoped<IUserRepository, EfUserRepository>();

            // Application services
            services.AddScoped<IAuthService, AuthService>();

            // SignalR hub registration occurs in Program.cs via AddSignalR

            return services;
        }
    }
}
