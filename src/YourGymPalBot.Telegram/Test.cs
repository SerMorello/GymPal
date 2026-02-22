using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;

namespace YourGymPalBot.Telegram;

public static class Test
{
    public static void TestMethod()
    {
        // Простейшая проверка
        var button = new KeyboardButton("Test");
        var keyboard = new ReplyKeyboardMarkup(new[] { button });
        
        // Если эти строки компилируются - пакет работает
        System.Console.WriteLine("Telegram.Bot работает!");
    }
}