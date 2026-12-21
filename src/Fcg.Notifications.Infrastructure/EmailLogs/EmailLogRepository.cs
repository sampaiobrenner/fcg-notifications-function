using Fcg.Notifications.Domain.EmailLogs;
using MongoDB.Driver;

namespace Fcg.Notifications.Infrastructure.EmailLogs;

internal sealed class EmailLogRepository : IEmailLogRepository
{
    private readonly IMongoCollection<EmailLogModel> _logs;

    public EmailLogRepository(IMongoCollection<EmailLogModel> logs) => _logs = logs;

    public Task<bool> ExistsByEventIdAsync(Guid eventId, CancellationToken cancellationToken)
        => _logs.Find(log => log.EventId == eventId).AnyAsync(cancellationToken);

    public Task AddAsync(EmailLog emailLog, CancellationToken cancellationToken)
        => _logs.InsertOneAsync(emailLog.PersistenceModel, options: null, cancellationToken);
}
