using Microsoft.Extensions.Caching.Memory;
using YourGymPalBot.Core.Interfaces;
using YourGymPalBot.Core.Models;

namespace YourGymPalBot.Infrastructure.Services;

public class DialogManager : IDialogManager
{
    private readonly IMemoryCache _cache;
    private readonly TimeSpan _defaultExpiration = TimeSpan.FromMinutes(30);

    public DialogManager(IMemoryCache cache)
    {
        _cache = cache;
    }

    private string GetCacheKey(long userId) => $"dialog_state_{userId}";

    public Task<DialogState?> GetStateAsync(long userId, CancellationToken cancellationToken = default)
    {
        var key = GetCacheKey(userId);
        if (_cache.TryGetValue(key, out DialogState? state) && state != null)
        {
            // Важно: возвращаем ТОТ ЖЕ объект, не копию
            return Task.FromResult<DialogState?>(state);
        }
        return Task.FromResult<DialogState?>(null);
    }

    public Task SetStateAsync(long userId, string dialog, string step, CancellationToken cancellationToken = default)
    {
        var state = new DialogState
        {
            UserId = userId,
            CurrentDialog = dialog,
            CurrentStep = step,
            Data = new Dictionary<string, object>()  // 👈 ВАЖНО: новый словарь
        };

        var key = GetCacheKey(userId);

        var cacheOptions = new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromHours(1),
            Priority = CacheItemPriority.NeverRemove
        };

        _cache.Set(key, state, cacheOptions);

        Console.WriteLine($"[DialogManager] ✅ Установлено новое состояние для {userId}: {dialog}/{step}");

        return Task.CompletedTask;
    }

    public async Task UpdateStateAsync(long userId, Action<DialogState> updateAction, CancellationToken cancellationToken = default)
    {
        var key = GetCacheKey(userId);

        // Получаем состояние из кэша
        if (!_cache.TryGetValue(key, out DialogState? state) || state == null)
        {
            Console.WriteLine($"[DialogManager] ❌ Состояние не найдено для {userId}, создаём новое");
            state = new DialogState
            {
                UserId = userId,
                CurrentDialog = "registration_questionnaire",
                CurrentStep = "unknown",
                Data = new Dictionary<string, object>()
            };
        }
        else
        {
            Console.WriteLine($"[DialogManager] ✅ Найдено состояние для {userId}");
            Console.WriteLine($"[DialogManager] Данные ДО обновления ({state.Data.Count} записей):");
            foreach (var kvp in state.Data)
            {
                Console.WriteLine($"   {kvp.Key}: {kvp.Value}");
            }
        }

        // Применяем изменения к ЭТОМУ ЖЕ объекту
        updateAction(state);

        Console.WriteLine($"[DialogManager] Данные ПОСЛЕ обновления ({state.Data.Count} записей):");
        foreach (var kvp in state.Data)
        {
            Console.WriteLine($"   {kvp.Key}: {kvp.Value}");
        }

        // Сохраняем обратно в кэш
        var cacheOptions = new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromHours(1),
            Priority = CacheItemPriority.NeverRemove
        };

        _cache.Set(key, state, cacheOptions);

        // Проверяем сохранение
        if (_cache.TryGetValue(key, out DialogState? verifyState))
        {
            Console.WriteLine($"[DialogManager] ✅ Верификация: сохранено {verifyState.Data.Count} записей");
        }
    }

    public Task ClearStateAsync(long userId, CancellationToken cancellationToken = default)
    {
        var key = GetCacheKey(userId);
        _cache.Remove(key);

        return Task.CompletedTask;
    }

    public Task<bool> HasActiveDialogAsync(long userId, CancellationToken cancellationToken = default)
    {
        var key = GetCacheKey(userId);
        return Task.FromResult(_cache.TryGetValue<DialogState>(key, out _));
    }
}
