using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using YourGymPalBot.Core.Interfaces;
using YourGymPalBot.Infrastructure.Data;
using YourGymPalBot.Infrastructure.Persistence;
using YourGymPalBot.Infrastructure.Services;

namespace YourGymPalBot.Infrastructure;

public static class ServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        // Регистрация DbContext (InMemory для начала)
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase("YourGymPalBotDb"));

        // Регистрация репозиториев и UnitOfWork
        services.AddScoped<IUserRepository, Data.Repositories.UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Регистрация сервисов
        services.AddScoped<IDialogManager, DialogManager>();

        return services;
    }
}