namespace YourGymPalBot.Telegram.Models;

public class TelegramOptions
{
    public string Token { get; set; } = string.Empty;
    public string WebhookUrl { get; set; } = string.Empty;
    public bool UseWebhooks { get; set; } = false;
}