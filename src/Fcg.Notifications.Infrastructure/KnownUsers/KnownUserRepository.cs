using Fcg.Notifications.Domain.KnownUsers;
using MongoDB.Driver;

namespace Fcg.Notifications.Infrastructure.KnownUsers;

internal sealed class KnownUserRepository : IKnownUserRepository
{
    private readonly IMongoCollection<KnownUserModel> _users;

    public KnownUserRepository(IMongoCollection<KnownUserModel> users) => _users = users;

    public async Task<KnownUser?> GetByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var model = await _users.Find(user => user.Id == userId).FirstOrDefaultAsync(cancellationToken);
        return model is null ? null : new KnownUser(model);
    }

    public Task SaveAsync(KnownUser knownUser, CancellationToken cancellationToken)
        => _users.ReplaceOneAsync(
            user => user.Id == knownUser.PersistenceModel.Id,
            knownUser.PersistenceModel,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
}
