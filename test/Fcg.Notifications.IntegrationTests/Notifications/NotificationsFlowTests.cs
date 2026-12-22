using System.Text.Json;
using Fcg.Notifications.Application;
using Fcg.Notifications.Application._Shared.Exceptions;
using Fcg.Notifications.Domain;
using Fcg.Notifications.Domain._Shared.Modules;
using Fcg.Notifications.Domain.EmailLogs;
using Fcg.Notifications.Domain.KnownUsers;
using Fcg.Notifications.Function.Notifications.NotifyPayment;
using Fcg.Notifications.Function.Notifications.WelcomeUser;
using Fcg.Notifications.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Testcontainers.MongoDb;

namespace Fcg.Notifications.IntegrationTests.Notifications;

/// <summary>Executa as funcoes com os mesmos modulos do <c>Program.cs</c> e um MongoDB real (Testcontainers).</summary>
public sealed class NotificationsFlowTests : IAsyncLifetime
{
    private readonly MongoDbContainer _mongo = new MongoDbBuilder("mongo:8").Build();
    private ServiceProvider _provider = null!;

    public async Task InitializeAsync()
    {
        await _mongo.StartAsync();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:Mongo"] = _mongo.GetConnectionString() })
            .Build();

        _provider = new ServiceCollection()
            .AddLogging()
            .AddModule<FcgNotificationsDomainModule>(configuration)
            .AddModule<FcgNotificationsApplicationModule>(configuration)
            .AddModule<FcgNotificationsInfrastructureModule>(configuration)
            .BuildServiceProvider();
    }

    public async Task DisposeAsync()
    {
        await _provider.DisposeAsync();
        await _mongo.DisposeAsync();
    }

    [Fact]
    public async Task CadastroECompra_DevemGravarUsuarioEEmails_SemRepetirOMesmoEvento()
    {
        var userId = Guid.CreateVersion7();
        var userCreated = Envelope(new { eventId = Guid.CreateVersion7(), userId, name = "Ada", email = "ada@fcg.dev" });
        var payment = Payment(userId, "Approved");

        await WelcomeAsync(userCreated);
        await WelcomeAsync(userCreated);
        await PayAsync(payment);
        await PayAsync(payment);
        await PayAsync(Payment(userId, "Rejected"));

        var user = await Collection<KnownUserModel>().Find(_ => true).SingleAsync();
        user.Id.Should().Be(userId);
        user.Email.Should().Be("ada@fcg.dev");

        var emails = await Collection<EmailLogModel>().Find(_ => true).ToListAsync();
        emails.Select(email => email.Kind).Should().BeEquivalentTo([EmailKind.Welcome, EmailKind.PurchaseConfirmed]);
        emails.Should().OnlyContain(email => email.ToEmail == "ada@fcg.dev");
    }

    [Fact]
    public async Task Compra_DeveFalhar_QuandoUsuarioAindaNaoConhecido()
        => await FluentActions.Awaiting(() => PayAsync(Payment(Guid.CreateVersion7(), "Approved"))).Should().ThrowAsync<UserNotKnownYetException>();

    private static string Payment(Guid userId, string status)
        => Envelope(new { eventId = Guid.CreateVersion7(), orderId = Guid.CreateVersion7(), userId, gameId = Guid.CreateVersion7(), price = 59.90m, status });

    private static string Envelope(object message) => JsonSerializer.Serialize(new { messageId = Guid.CreateVersion7(), message });

    private Task WelcomeAsync(string body) => RunAsync<WelcomeUserFunction>(function => function.RunAsync(body, CancellationToken.None));

    private Task PayAsync(string body) => RunAsync<NotifyPaymentFunction>(function => function.RunAsync(body, CancellationToken.None));

    private async Task RunAsync<TFunction>(Func<TFunction, Task> run)
    {
        await using var scope = _provider.CreateAsyncScope();
        await run(ActivatorUtilities.CreateInstance<TFunction>(scope.ServiceProvider));
    }

    private IMongoCollection<T> Collection<T>() => _provider.GetRequiredService<IMongoCollection<T>>();
}
