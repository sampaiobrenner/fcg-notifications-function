namespace Fcg.Notifications.Domain.KnownUsers;

public interface IKnownUserRepository
{
    Task<KnownUser?> GetByIdAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Inclui ou atualiza (upsert).</summary>
    Task SaveAsync(KnownUser knownUser, CancellationToken cancellationToken);
}
