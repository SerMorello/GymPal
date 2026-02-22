namespace YourGymPalBot.Application.Services;

public interface ITelegramService
{
    Task StartAsync(CancellationToken cancellationToken = default);
    Task StopAsync(CancellationToken cancellationToken = default);
    Task SendMessageAsync(long chatId, string message, CancellationToken cancellationToken = default);
    Task SendMessageWithKeyboardAsync(long chatId, string message, IEnumerable<string> buttons, CancellationToken cancellationToken = default);
}