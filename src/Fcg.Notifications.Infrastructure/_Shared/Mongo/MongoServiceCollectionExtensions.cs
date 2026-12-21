using Fcg.Notifications.Domain._Shared.Models;
using Fcg.Notifications.Domain.EmailLogs;
using Fcg.Notifications.Domain.KnownUsers;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace Fcg.Notifications.Infrastructure._Shared.Mongo;

internal static class MongoServiceCollectionExtensions
{
    private const string DefaultDatabase = "fcg_notifications";
    private const string KnownUsersCollection = "known_users";
    private const string EmailLogCollection = "email_log";

    public static IServiceCollection AddMongo(this IServiceCollection services, string connectionString)
    {
        ConventionRegistry.Register(
            "fcg",
            new ConventionPack { new CamelCaseElementNameConvention(), new EnumRepresentationConvention(BsonType.String) },
            type => type.Namespace?.StartsWith("Fcg.", StringComparison.Ordinal) == true);
        BsonSerializer.TryRegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
        BsonClassMap.TryRegisterClassMap<PersistenceModelBase>(map =>
        {
            map.AutoMap();
            map.MapIdMember(model => model.Id);
        });

        var url = new MongoUrl(connectionString);
        services.AddSingleton<IMongoClient>(_ => new MongoClient(url));
        services.AddSingleton(provider => provider.GetRequiredService<IMongoClient>().GetDatabase(url.DatabaseName ?? DefaultDatabase));
        services.AddSingleton(provider => provider.GetRequiredService<IMongoDatabase>().GetCollection<KnownUserModel>(KnownUsersCollection));
        services.AddSingleton(provider => provider.GetRequiredService<IMongoDatabase>().GetCollection<EmailLogModel>(EmailLogCollection));

        return services;
    }
}
