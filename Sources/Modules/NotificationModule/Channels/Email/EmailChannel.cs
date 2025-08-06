using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using NotificationModule.Contracts;

namespace NotificationModule.Channels.Email;

public class EmailChannel(IConfiguration _configuration, ILogger<EmailChannel> _logger) : INotificationChannel<EmailChannelPayload>
{
    public string ChannelName => nameof(EmailChannel).ToLower().Replace("channel", "");

    public async Task SendAsync(EmailChannelPayload payload, CancellationToken ct = default)
    {
        try
        {
            var emailMessage = new MimeMessage();
            var smtpSettings = _configuration.GetSection("EmailSettings").Get<EmailSmtpSettings>();
            if (smtpSettings == null || smtpSettings is
                {
                    FromEmail: "", FromName: "", SmtpServer: "", Username: "", Password: ""
                }) throw new InvalidOperationException("EmailSettings configuration is missing.");

            emailMessage.From.Add(new MailboxAddress(smtpSettings.FromName, smtpSettings.FromEmail));
            emailMessage.To.Add(new MailboxAddress(payload.RecipientName, payload.RecipientEmail));
            emailMessage.Subject = payload.Subject;
            emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = payload.Message };

            using var client = new SmtpClient();
            if (smtpSettings.Port < 1) throw new InvalidOperationException("EmailSettings:Port is not configured.");
            client.ServerCertificateValidationCallback = (s, c, h, e) => true;
            await client.ConnectAsync(smtpSettings.SmtpServer, smtpSettings.Port, SecureSocketOptions.Auto, ct);
            await client.AuthenticateAsync(smtpSettings.Username, smtpSettings.Password, ct);
            await client.SendAsync(emailMessage);
            client.Disconnect(true, ct);
            _logger.LogInformation("Email sent successfully to {ToEmail} with subject: {Subject}", payload.RecipientEmail, payload.Subject);
        }
        catch (Exception e)
        {
            _logger.LogError("Error when sending email:\n{Message}", e.Message);
            throw new InvalidOperationException(e.Message);
        }
    }
}
