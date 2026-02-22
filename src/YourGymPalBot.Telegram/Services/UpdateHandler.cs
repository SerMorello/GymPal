using MediatR;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using YourGymPalBot.Application.Features.Users.Commands;

namespace YourGymPalBot.Telegram.Services;

public class UpdateHandler
{
    private readonly IMediator _mediator;
    private readonly ILogger<UpdateHandler> _logger;

    public UpdateHandler(
        IMediator mediator,
        ILogger<UpdateHandler> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task HandleAsync(
        Update update,
        ITelegramBotClient botClient,
        CancellationToken cancellationToken)
    {
        switch (update.Type)
        {
            case UpdateType.Message:
                await HandleMessageAsync(update.Message!, botClient, cancellationToken);
                break;

            case UpdateType.CallbackQuery:
                await HandleCallbackQueryAsync(update.CallbackQuery!, botClient, cancellationToken);
                break;

            default:
                _logger.LogDebug("⚠️ Неизвестный тип обновления: {UpdateType}", update.Type);
                break;
        }
    }

    private async Task HandleMessageAsync(
        Message message,
        ITelegramBotClient botClient,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(message.Text))
        {
            return;
        }

        var userId = message.From?.Id ?? 0;
        var chatId = message.Chat.Id;
        var messageText = message.Text;

        _logger.LogInformation("📝 Сообщение от {UserId}: {Message}", userId, messageText);

        // Тестовая команда
        if (messageText == "/test")
        {
            await HandleTestCommand(chatId, botClient, cancellationToken);
            return;
        }

        // Основные команды
        if (messageText == "/start")
        {
            await HandleStartCommand(userId, chatId, botClient, cancellationToken);
            return;
        }

        if (messageText == "/help")
        {
            await HandleHelpCommand(chatId, botClient, cancellationToken);
            return;
        }

        if (messageText == "/cancel")
        {
            await HandleCancelCommand(chatId, botClient, cancellationToken);
            return;
        }

        // Ответ на вопрос анкеты
        await HandleQuestionnaireAnswer(userId, chatId, messageText, botClient, cancellationToken);
    }

    private async Task HandleTestCommand(
        long chatId,
        ITelegramBotClient botClient,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("🧪 Тестовая команда");

        var row = new List<KeyboardButton>
        {
            new KeyboardButton("🔴 Тест 1"),
            new KeyboardButton("🟢 Тест 2"),
            new KeyboardButton("🔵 Тест 3")
        };

        var keyboard = new ReplyKeyboardMarkup(row)
        {
            ResizeKeyboard = true,
            OneTimeKeyboard = true
        };

        await botClient.SendMessage(
            chatId: chatId,
            text: "🧪 ТЕСТОВАЯ КЛАВИАТУРА",
            replyMarkup: keyboard,
            cancellationToken: cancellationToken
        );
    }

    private async Task HandleStartCommand(
        long userId,
        long chatId,
        ITelegramBotClient botClient,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("▶️ /start от {UserId}", userId);

        var command = new StartRegistrationQuestionnaireCommand
        {
            UserId = userId,
            TelegramChatId = chatId
        };

        var response = await _mediator.Send(command, cancellationToken);

        if (!response.Success)
        {
            await botClient.SendMessage(
                chatId: chatId,
                text: response.Message ?? "❌ Ошибка. Попробуйте позже.",
                cancellationToken: cancellationToken
            );
            return;
        }

        if (response.Options != null && response.Options.Any())
        {
            var inlineKeyboard = CreateInlineKeyboard(response.Options);
            await botClient.SendMessage(
                chatId: chatId,
                text: response.Message!,
                replyMarkup: inlineKeyboard,
                cancellationToken: cancellationToken
            );
            return;
        }

        await botClient.SendMessage(
            chatId: chatId,
            text: response.Message!,
            cancellationToken: cancellationToken
        );
    }

    private async Task HandleHelpCommand(
        long chatId,
        ITelegramBotClient botClient,
        CancellationToken cancellationToken)
    {
        var helpText = @"
🤖 **YourGymPalBot - Помощь**

Доступные команды:
/start - Начать регистрацию
/help - Показать эту справку
/cancel - Отменить текущее действие

Как пользоваться:
1️⃣ Отправьте /start для регистрации
2️⃣ Ответьте на несколько вопросов о себе
3️⃣ Получите персональную программу тренировок

❓ Если у вас возникли проблемы, просто отправьте /start заново
";

        await botClient.SendMessage(
            chatId: chatId,
            text: helpText,
            parseMode: ParseMode.Markdown,
            cancellationToken: cancellationToken
        );
    }

    private async Task HandleCancelCommand(
        long chatId,
        ITelegramBotClient botClient,
        CancellationToken cancellationToken)
    {
        await botClient.SendMessage(
            chatId: chatId,
            text: "✅ Текущее действие отменено. Отправьте /start чтобы начать заново.",
            replyMarkup: new ReplyKeyboardRemove(),
            cancellationToken: cancellationToken
        );
    }

    private async Task HandleQuestionnaireAnswer(
        long userId,
        long chatId,
        string answer,
        ITelegramBotClient botClient,
        CancellationToken cancellationToken)
    {
        var command = new ProcessQuestionnaireAnswerCommand
        {
            UserId = userId,
            TelegramChatId = chatId,
            Answer = answer
        };

        var response = await _mediator.Send(command, cancellationToken);

        if (!response.Success)
        {
            await botClient.SendMessage(
                chatId: chatId,
                text: response.ErrorMessage ?? "❌ Ошибка. Попробуйте снова.",
                cancellationToken: cancellationToken
            );
            return;
        }

        if (response.IsCompleted)
        {
            var menuKeyboard = new ReplyKeyboardMarkup(new[]
            {
                new[] { new KeyboardButton("💪 Тренировка дня") },
                new[] { new KeyboardButton("📊 Мой прогресс") },
                new[] { new KeyboardButton("⚙️ Настройки") }
            })
            {
                ResizeKeyboard = true
            };

            await botClient.SendMessage(
                chatId: chatId,
                text: response.Message!,
                replyMarkup: menuKeyboard,
                cancellationToken: cancellationToken
            );
            return;
        }

        if (response.Options != null && response.Options.Any())
        {
            var inlineKeyboard = CreateInlineKeyboard(response.Options);
            await botClient.SendMessage(
                chatId: chatId,
                text: response.NextQuestion!,
                replyMarkup: inlineKeyboard,
                cancellationToken: cancellationToken
            );
        }
        else
        {
            await botClient.SendMessage(
                chatId: chatId,
                text: response.NextQuestion!,
                cancellationToken: cancellationToken
            );
        }
    }

    private async Task HandleCallbackQueryAsync(
        CallbackQuery callbackQuery,
        ITelegramBotClient botClient,
        CancellationToken cancellationToken)
    {
        var userId = callbackQuery.From.Id;
        var chatId = callbackQuery.Message?.Chat.Id ?? 0;
        var data = callbackQuery.Data;

        _logger.LogInformation("🔘 Callback {Data} от {UserId}", data, userId);

        await botClient.AnswerCallbackQuery(
            callbackQuery.Id,
            cancellationToken: cancellationToken
        );

        if (data != null && data.StartsWith("answer_"))
        {
            var selectedText = callbackQuery.Message?.ReplyMarkup?.InlineKeyboard
                ?.SelectMany(row => row)
                ?.FirstOrDefault(btn => btn.CallbackData == data)
                ?.Text;

            if (!string.IsNullOrEmpty(selectedText))
            {
                await HandleQuestionnaireAnswer(userId, chatId, selectedText, botClient, cancellationToken);
            }
        }
    }

    private InlineKeyboardMarkup CreateInlineKeyboard(List<string> options)
    {
        var keyboardButtons = new List<List<InlineKeyboardButton>>();

        for (int i = 0; i < options.Count; i++)
        {
            var row = new List<InlineKeyboardButton>
            {
                InlineKeyboardButton.WithCallbackData(
                    text: options[i],
                    callbackData: $"answer_{i}"
                )
            };
            keyboardButtons.Add(row);
        }

        return new InlineKeyboardMarkup(keyboardButtons);
    }
}