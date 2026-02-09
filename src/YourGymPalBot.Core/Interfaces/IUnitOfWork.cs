using YourGymPalBot.Core.Entities;
using YourGymPalBot.Core.Enums;

namespace YourGymPalBot.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository UserRepository { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}

public interface IUserRepository : IRepository<Entities.User>
{
    Task<Entities.User?> GetByTelegramIdAsync(long telegramId, CancellationToken cancellationToken = default);
    Task<Entities.User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Entities.User>> GetUsersBySubscriptionTierAsync(SubscriptionTier tier, CancellationToken cancellationToken = default);
}