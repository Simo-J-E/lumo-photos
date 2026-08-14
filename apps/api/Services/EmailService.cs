using System.Net;
using System.Net.Mail;

namespace LumoPhotos.Api.Services;

public interface IEmailService
{
    Task SendAsync(string recipient, string subject, string text, CancellationToken cancellationToken = default);
}

public sealed class DevelopmentEmailService(IConfiguration configuration, ILogger<DevelopmentEmailService> logger) : IEmailService
{
    public async Task SendAsync(string recipient, string subject, string text, CancellationToken cancellationToken = default)
    {
        try
        {
            using var client = new SmtpClient(configuration["App:SmtpHost"] ?? "mailpit", int.TryParse(configuration["App:SmtpPort"], out var port) ? port : 1025)
            {
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = CredentialCache.DefaultNetworkCredentials
            };
            using var message = new MailMessage("bookings@lumo.local", recipient, subject, text);
            await client.SendMailAsync(message, cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Development email could not be sent to {Recipient}", recipient);
        }
    }
}

