using Fcg.Notifications.Application._Shared.Email;
using Fcg.Notifications.Domain._Shared.Modules;
using Fcg.Notifications.Domain.EmailLogs;
using Fcg.Notifications.Domain.KnownUsers;
using Fcg.Notifications.Infrastructure._Shared.Mongo;
using Fcg.Notifications.Infrastructure.Email;
using Fcg.Notifications.Infrastructure.EmailLogs;
using Fcg.Notifications.Infrastructure.KnownUsers;
using Fcg.Notifications.Infrastructure.Properties;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Fcg.Notifications.Infrastructure;

public sealed class FcgNotificationsInfrastructureModule : IModule
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Mongo");

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(InfrastructureResources.ConnectionStringMongoAusente);

        services.AddMongo(connectionString);
        services.AddScoped<IKnownUserRepository, KnownUserRepository>();
        services.AddScoped<IEmailLogRepository, EmailLogRepository>();
        services.AddSingleton<IEmailSender, ConsoleEmailSender>();
    }
}
