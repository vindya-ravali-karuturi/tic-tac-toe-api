using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicTacToe.Application.Context;
using TicTacToe.Application.Interfaces;
using TicTacToe.Infrastructure.Context;
using TicTacToe.Infrastructure.Services;
using TicTacToe.Infrastructure.SignalR;

namespace TicTacToe.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureLayer(this IServiceCollection services, IConfiguration configuration)
        {

            // DbContext is registered
            services.AddDbContext<EntityContext>(opt =>
                opt.UseSqlServer(configuration.GetConnectionString("Entities")));

            services.AddSignalR();

            services.AddScoped<IEntityContext>(provider => provider.GetRequiredService<EntityContext>());
            services.AddTransient<ITokenGeneratorService, TokenGeneratorService>();
            services.AddSingleton<IHubNotifier, SignalRGameNotifier>();
            services.AddSingleton<IUserIdProvider, SignalRUserIdProvider>();

            return services;
        }
    }
}
