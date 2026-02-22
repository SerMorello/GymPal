using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using YourGymPalBot.Application.Services;  // 👈 ТОЛЬКО ЭТОТ using!

namespace YourGymPalBot.Telegram.Services;

public class TelegramBotHostedService : IHostedService
{
    private readonly ITelegramService _telegramService;
    private readonly ILogger<TelegramBotHostedService> _logger;

    public TelegramBotHostedService(
        ITelegramService telegramService,
        ILogger<TelegramBotHostedService> logger)
    {
        _telegramService = telegramService;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("🚀 Запуск Telegram бота...");

        try
        {
            await _telegramService.StartAsync(cancellationToken);
            _logger.LogInformation("✅ Telegram бот успешно запущен");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Ошибка при запуске Telegram бота");
            throw;
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("🛑 Остановка Telegram бота...");

        try
        {
            await _telegramService.StopAsync(cancellationToken);
            _logger.LogInformation("✅ Telegram бот остановлен");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Ошибка при остановке Telegram бота");
        }
    }
}