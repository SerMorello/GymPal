using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using YourGymPalBot.Application.Services;
using YourGymPalBot.Telegram.Services;

namespace YourGymPalBot.Telegram;

public static class ServiceRegistration
{
    public static IServiceCollection AddTelegramServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Регистрируем настройки
        services.Configure<TelegramBotOptions>(
            configuration.GetSection("TelegramBot"));

        // 👇 УПРОЩАЕМ: регистрируем TelegramBotClient напрямую
        services.AddSingleton<ITelegramBotClient>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<TelegramBotOptions>>().Value;
            return new TelegramBotClient(options.Token);
        });

        // Регистрируем сервисы
        services.AddScoped<UpdateHandler>();
        services.AddSingleton<ITelegramService, TelegramBotService>();
        services.AddHostedService<TelegramBotHostedService>();

        return services;
    }
}