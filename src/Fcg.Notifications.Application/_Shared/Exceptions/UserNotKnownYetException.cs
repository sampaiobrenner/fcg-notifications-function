using Fcg.Notifications.Application.Properties;

namespace Fcg.Notifications.Application._Shared.Exceptions;

/// <summary>
/// O usuario ainda nao chegou na projecao <c>known_users</c> (o <c>PaymentProcessedEvent</c> chegou antes do
/// <c>UserCreatedEvent</c>). Nao herda de <c>BusinessException</c> de proposito: a funcao falha e o
/// trigger do RabbitMQ entrega a mensagem de novo (ate 5 tentativas).
/// </summary>
public sealed class UserNotKnownYetException : Exception
{
    public UserNotKnownYetException(Guid userId)
        : base(string.Format(ApplicationResources.UsuarioAindaNaoConhecido, userId))
    {
        UserId = userId;
    }

    public Guid UserId { get; }
}
