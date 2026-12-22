namespace Fcg.Notifications.Application._Shared.Email;

/// <summary>
/// Porta de saida para envio de e-mails. O envio e simulado (log estruturado no console).
/// </summary>
public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
