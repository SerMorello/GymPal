using YourGymPalBot.Core.Models;

namespace YourGymPalBot.Core.Interfaces;

public interface IDialogManager
{
    Task<DialogState?> GetStateAsync(long userId, CancellationToken cancellationToken = default);
    Task SetStateAsync(long userId, string dialog, string step, CancellationToken cancellationToken = default);
    Task UpdateStateAsync(long userId, Action<DialogState> updateAction, CancellationToken cancellationToken = default);
    Task ClearStateAsync(long userId, CancellationToken cancellationToken = default);
    Task<bool> HasActiveDialogAsync(long userId, CancellationToken cancellationToken = default);
}