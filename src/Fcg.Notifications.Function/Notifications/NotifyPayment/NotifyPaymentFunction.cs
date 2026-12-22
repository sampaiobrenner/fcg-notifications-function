using Fcg.Contracts.Events.V1;
using Fcg.Notifications.Application._Shared.Parsers;
using Fcg.Notifications.Application.Notifications.NotifyPayment;
using Fcg.Notifications.Function._Shared.Messaging;
using MediatR;
using Microsoft.Azure.Functions.Worker;

namespace Fcg.Notifications.Function.Notifications.NotifyPayment;

/// <summary>Acionada por cada mensagem da fila <c>notifications.payment-processed</c> (nome na variavel <c>Messaging__Queues__NotificationsPaymentProcessed</c>).</summary>
public sealed class NotifyPaymentFunction
{
    private readonly ISender _sender;
    private readonly IParser<PaymentProcessedEvent, NotifyPaymentCommand> _parser;

    public NotifyPaymentFunction(ISender sender, IParser<PaymentProcessedEvent, NotifyPaymentCommand> parser)
    {
        _sender = sender;
        _parser = parser;
    }

    // O parametro nao pode se chamar "body": o trigger ja usa esse nome para os dados da mensagem.
    [Function(nameof(NotifyPaymentFunction))]
    public Task RunAsync(
        [RabbitMQTrigger("%Messaging:Queues:NotificationsPaymentProcessed%", ConnectionStringSetting = "RabbitMqConnection")] string envelope,
        CancellationToken cancellationToken)
        => _sender.Send(_parser.Parse(MassTransitEnvelope.Read<PaymentProcessedEvent>(envelope))!, cancellationToken);
}
