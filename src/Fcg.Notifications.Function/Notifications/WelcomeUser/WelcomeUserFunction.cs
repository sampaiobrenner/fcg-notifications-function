using Fcg.Contracts.Events.V1;
using Fcg.Notifications.Application._Shared.Parsers;
using Fcg.Notifications.Application.Notifications.WelcomeUser;
using Fcg.Notifications.Function._Shared.Messaging;
using MediatR;
using Microsoft.Azure.Functions.Worker;

namespace Fcg.Notifications.Function.Notifications.WelcomeUser;

/// <summary>Acionada por cada mensagem da fila <c>notifications.user-created</c> (nome na variavel <c>Messaging__Queues__NotificationsUserCreated</c>).</summary>
public sealed class WelcomeUserFunction
{
    private readonly ISender _sender;
    private readonly IParser<UserCreatedEvent, WelcomeUserCommand> _parser;

    public WelcomeUserFunction(ISender sender, IParser<UserCreatedEvent, WelcomeUserCommand> parser)
    {
        _sender = sender;
        _parser = parser;
    }

    // O parametro nao pode se chamar "body": o trigger ja usa esse nome para os dados da mensagem.
    [Function(nameof(WelcomeUserFunction))]
    public Task RunAsync(
        [RabbitMQTrigger("%Messaging:Queues:NotificationsUserCreated%", ConnectionStringSetting = "RabbitMqConnection")] string envelope,
        CancellationToken cancellationToken)
        => _sender.Send(_parser.Parse(MassTransitEnvelope.Read<UserCreatedEvent>(envelope))!, cancellationToken);
}
