using System.Text.Json;
using Fcg.Contracts.Events.V1;
using Fcg.Notifications.Application.Notifications.NotifyPayment;
using Fcg.Notifications.Application.Notifications.WelcomeUser;
using Fcg.Notifications.Function.Notifications.NotifyPayment;
using Fcg.Notifications.Function.Notifications.WelcomeUser;
using MediatR;
using Moq;

namespace Fcg.Notifications.UnitTests.Function.Notifications;

/// <summary>Envelopes no formato publicado pelo MassTransit, com os payloads de exemplo do fcg-contracts.</summary>
public class FunctionsTests
{
    private static readonly Guid UserId = Guid.Parse("0199a1b2-0000-7000-8000-0000000000a1");

    private readonly Mock<ISender> _sender = new();

    [Fact]
    public async Task WelcomeUser_DeveEnviarComando_QuandoMensagemRecebida()
    {
        const string body = """
            {
              "messageId": "0199a1b2-0000-7000-8000-00000000ffff",
              "messageType": [ "urn:message:fcg:user-created:v1" ],
              "message": {
                "eventId": "0199a1b2-0000-7000-8000-000000000001",
                "occurredAt": "2026-10-01T12:00:00Z",
                "userId": "0199a1b2-0000-7000-8000-0000000000a1",
                "name": "Ada Lovelace",
                "email": "ada@fcg.dev"
              }
            }
            """;

        await new WelcomeUserFunction(_sender.Object, new WelcomeUserCommandParser()).RunAsync(body, CancellationToken.None);

        _sender.Verify(sender => sender.Send(
            new WelcomeUserCommand(Guid.Parse("0199a1b2-0000-7000-8000-000000000001"), UserId, "Ada Lovelace", "ada@fcg.dev"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("199.90", "\"Approved\"")]
    [InlineData("\"199.90\"", "1")]
    public async Task NotifyPayment_DeveEnviarComando_QuandoMensagemRecebida(string price, string status)
    {
        var body = $$"""
            {
              "messageType": [ "urn:message:fcg:payment-processed:v1" ],
              "message": {
                "eventId": "0199a1b2-0000-7000-8000-000000000003",
                "occurredAt": "2026-10-01T12:05:02Z",
                "orderId": "0199a1b2-0000-7000-8000-0000000000c1",
                "userId": "0199a1b2-0000-7000-8000-0000000000a1",
                "gameId": "0199a1b2-0000-7000-8000-0000000000b1",
                "price": {{price}},
                "status": {{status}},
                "reason": null
              }
            }
            """;

        await new NotifyPaymentFunction(_sender.Object, new NotifyPaymentCommandParser()).RunAsync(body, CancellationToken.None);

        _sender.Verify(sender => sender.Send(
            new NotifyPaymentCommand(
                Guid.Parse("0199a1b2-0000-7000-8000-000000000003"),
                Guid.Parse("0199a1b2-0000-7000-8000-0000000000c1"),
                UserId,
                199.90m,
                PaymentStatus.Approved,
                null),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RunAsync_DeveFalhar_QuandoEnvelopeSemMensagem()
    {
        var act = () => new WelcomeUserFunction(_sender.Object, new WelcomeUserCommandParser()).RunAsync("{}", CancellationToken.None);

        await act.Should().ThrowAsync<JsonException>();
    }
}
