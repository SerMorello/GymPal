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
        if (_cache.TryGetValue<DialogState>(key, out var state))
        {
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
            CurrentStep = step
        };

        var key = GetCacheKey(userId);
        _cache.Set(key, state, _defaultExpiration);

        return Task.CompletedTask;
    }

    public Task UpdateStateAsync(long userId, Action<DialogState> updateAction, CancellationToken cancellationToken = default)
    {
        var key = GetCacheKey(userId);
        if (_cache.TryGetValue<DialogState>(key, out var state))
        {
            updateAction(state!);
            state!.UpdatedAt = DateTime.UtcNow;
            _cache.Set(key, state, _defaultExpiration);
        }

        return Task.CompletedTask;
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