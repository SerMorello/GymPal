using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace YourGymPalBot.Telegram;

public static class ServiceRegistration
{
    public static IServiceCollection AddTelegramServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        // Пока просто возвращаем services
        return services;
    }
}
