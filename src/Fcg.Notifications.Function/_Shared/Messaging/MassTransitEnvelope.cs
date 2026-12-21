using System.Text.Json;
using System.Text.Json.Serialization;

namespace Fcg.Notifications.Function._Shared.Messaging;

/// <summary>
/// Os servicos publicam com MassTransit, que embrulha o evento em um envelope JSON
/// (<c>{ "messageId": ..., "messageType": [...], "message": { evento } }</c>). A funcao usa somente o evento.
/// </summary>
public static class MassTransitEnvelope
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new DecimalNumberJsonConverter(), new JsonStringEnumConverter() }
    };

    public static TEvent Read<TEvent>(string body) where TEvent : class
        => JsonSerializer.Deserialize<Envelope<TEvent>>(body, Options)?.Message
           ?? throw new JsonException("Envelope do MassTransit sem o campo 'message'.");

    private sealed record Envelope<TEvent>(TEvent? Message);
}
