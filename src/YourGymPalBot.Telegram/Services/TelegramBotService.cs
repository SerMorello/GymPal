using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using YourGymPalBot.Application.Services;

namespace YourGymPalBot.Telegram.Services;

public class TelegramBotService : ITelegramService
{
    private readonly TelegramBotOptions _options;
    private readonly ILogger<TelegramBotService> _logger;
    
    public TelegramBotService(
        IOptions<TelegramBotOptions> options,
        ILogger<TelegramBotService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }
    
    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Telegram bot service starting...");
        
        if (string.IsNullOrEmpty(_options.Token))
        {
            _logger.LogWarning("Telegram bot token is not configured");
        }
        else
        {
            _logger.LogInformation("Telegram bot token configured");
        }
        
        return Task.CompletedTask;
    }
    
    public Task StopAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Telegram bot service stopping...");
        return Task.CompletedTask;
    }
    
    public Task SendMessageAsync(long chatId, string message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Would send message to chat {ChatId}: {Message}", chatId, message);
        return Task.CompletedTask;
    }
}
