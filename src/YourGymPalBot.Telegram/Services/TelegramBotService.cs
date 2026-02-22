using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;  
using YourGymPalBot.Application.Services;

namespace YourGymPalBot.Telegram.Services;

public class TelegramBotService : ITelegramService, IUpdateHandler
{
    private readonly TelegramBotOptions _options;
    private readonly ILogger<TelegramBotService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private ITelegramBotClient? _botClient;

    public TelegramBotService(
        IOptions<TelegramBotOptions> options,
        ILogger<TelegramBotService> logger,
        IServiceProvider serviceProvider)
    {
        _options = options.Value;
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("🚀 Запуск Telegram бота...");

        if (string.IsNullOrEmpty(_options.Token))
        {
            _logger.LogError("❌ Токен Telegram бота не настроен!");
            return;
        }

        try
        {
            _botClient = new TelegramBotClient(_options.Token);

            // Удаляем вебхук для polling режима
            await _botClient.DeleteWebhook(cancellationToken: cancellationToken);

            var me = await _botClient.GetMe(cancellationToken);
            _logger.LogInformation("✅ Бот авторизован: @{Username}", me.Username);

            var receiverOptions = new ReceiverOptions
            {
                AllowedUpdates = new[]
                {
                    UpdateType.Message,
                    UpdateType.CallbackQuery
                }
            };

            _botClient.StartReceiving(
                updateHandler: this,
                receiverOptions: receiverOptions,
                cancellationToken: cancellationToken
            );

            _logger.LogInformation("✅ Бот успешно запущен и ожидает сообщения");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Ошибка при запуске бота");
            throw;
        }
    }

    public Task StopAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("🛑 Остановка Telegram бота...");
        _botClient = null;
        _logger.LogInformation("✅ Бот остановлен");
        return Task.CompletedTask;
    }

    // 👇 ПРОСТОЙ МЕТОД БЕЗ КЛАВИАТУРЫ
    public async Task SendMessageAsync(
        long chatId,
        string message,
        CancellationToken cancellationToken = default)
    {
        if (_botClient == null)
        {
            _logger.LogWarning("⚠️ Бот не инициализирован, сообщение не отправлено");
            return;
        }

        try
        {
            await _botClient.SendMessage(
                chatId: chatId,
                text: message,
                cancellationToken: cancellationToken
            );

            _logger.LogDebug("📤 Сообщение отправлено в чат {ChatId}", chatId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Ошибка отправки сообщения в чат {ChatId}", chatId);
            throw;
        }
    }

    // 👇 МЕТОД С КЛАВИАТУРОЙ
    public async Task SendMessageWithKeyboardAsync(
        long chatId,
        string message,
        IEnumerable<string> buttons,
        CancellationToken cancellationToken = default)
    {
        if (_botClient == null)
        {
            _logger.LogWarning("⚠️ Бот не инициализирован, сообщение не отправлено");
            return;
        }

        try
        {
            var keyboardButtons = buttons
                .Select(b => new KeyboardButton(b))
                .ToList();

            var replyMarkup = new ReplyKeyboardMarkup(keyboardButtons)
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = true
            };

            await _botClient.SendMessage(
                chatId: chatId,
                text: message,
                replyMarkup: replyMarkup,
                cancellationToken: cancellationToken
            );

            _logger.LogDebug("📤 Сообщение с клавиатурой отправлено в чат {ChatId}", chatId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Ошибка отправки сообщения с клавиатурой в чат {ChatId}", chatId);
            throw;
        }
    }

    public async Task HandleUpdateAsync(
        ITelegramBotClient botClient,
        Update update,
        CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var updateHandler = scope.ServiceProvider.GetRequiredService<UpdateHandler>();
            await updateHandler.HandleAsync(update, botClient, cancellationToken);

            _logger.LogInformation("✅ ОБНОВЛЕНИЕ ОБРАБОТАНО: {UpdateId}", update.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Ошибка при обработке обновления {UpdateId}", update.Id);
        }
    }

    public async Task HandleErrorAsync(
        ITelegramBotClient botClient,
        Exception exception,
        HandleErrorSource source,
        CancellationToken cancellationToken)
    {
        var errorMessage = exception switch
        {
            ApiRequestException apiEx =>
                $"Telegram API Error: [{apiEx.ErrorCode}] {apiEx.Message}",
            _ => exception.ToString()
        };

        _logger.LogError(exception, "❌ Ошибка: {ErrorMessage}", errorMessage);
        await Task.CompletedTask;
    }
}