using LRentACar.Core;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace LRentACar.Infrastructure;

public sealed class ReservationEmailNotifier(
    IConfiguration configuration, ILogger<ReservationEmailNotifier> logger)
{
    public async Task NotifyCreatedAsync(Reservation reservation, BusinessSettings business)
    {
        // This operation runs only after the reservation has committed. SMTP errors must not
        // turn that successful registration into a failed form submission or a duplicate.
        try
        {
            var options = configuration.GetSection("Smtp").Get<SmtpOptions>() ?? new SmtpOptions();
            if (!options.Enabled) return;
            var security = ValidateOptions(options);
            var recipient = Address(business.Email, "BusinessSettings.Email");
            var sender = Address(string.IsNullOrWhiteSpace(options.FromAddress)
                ? options.Username : options.FromAddress, "Smtp:FromAddress");
            sender.Name = string.IsNullOrWhiteSpace(options.FromName) ? business.Name : options.FromName;
            var publicBaseUri = PublicBaseUri(configuration["Seo:PublicBaseUrl"]);
            var content = ReservationEmailMessage.Create(reservation, business, publicBaseUri);
            using var message = new MimeMessage();
            message.From.Add(sender);
            message.To.Add(recipient);
            message.Subject = content.Subject;
            message.Body = new BodyBuilder
            {
                TextBody = content.Body,
                HtmlBody = ReservationEmailTemplate.Render(content, business, publicBaseUri)
            }.ToMessageBody();

            // Use a separate bounded token: disconnecting the visitor after SQL committed
            // must not cancel the notification. Do not start an unobserved scoped task.
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(options.TimeoutSeconds));
            using var client = new SmtpClient { Timeout = options.TimeoutSeconds * 1000 };
            await client.ConnectAsync(options.Host.Trim(), options.Port, security, timeout.Token);
            await client.AuthenticateAsync(options.Username.Trim(), options.Password, timeout.Token);
            await client.SendAsync(new SmtpSendRequest(message), timeout.Token);
            logger.LogInformation("SMTP accepted the notification for reservation {ReservationId}.", reservation.Id);
            // Disposal closes the connection even if QUIT fails after SMTP accepted DATA.
            try { await client.DisconnectAsync(true, timeout.Token); }
            catch (Exception exception) when (exception is IOException or OperationCanceledException or SmtpCommandException or SmtpProtocolException)
            {
                logger.LogWarning("SMTP disconnect failed after accepting reservation {ReservationId}; failure type: {FailureType}.",
                    reservation.Id, exception.GetType().Name);
            }
        }
        catch (SmtpConfigurationException exception)
        {
            logger.LogWarning("Reservation {ReservationId} was saved, but its notification was not sent. Check {ConfigurationKey}.",
                reservation.Id, exception.ConfigurationKey);
        }
        catch (Exception exception)
        {
            // Server exception messages can contain addresses or authentication details.
            // Log only the type and technical reservation ID, never the exception/body.
            logger.LogWarning("Reservation {ReservationId} was saved, but SMTP acceptance of its notification could not be confirmed; failure type: {FailureType}.",
                reservation.Id, exception.GetType().Name);
        }
    }

    private static SecureSocketOptions ValidateOptions(SmtpOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Host) || Uri.CheckHostName(options.Host.Trim()) == UriHostNameType.Unknown)
            throw new SmtpConfigurationException("Smtp:Host");
        if (options.Port is < 1 or > 65535) throw new SmtpConfigurationException("Smtp:Port");
        if (string.IsNullOrWhiteSpace(options.Username) || options.Username.Any(char.IsControl))
            throw new SmtpConfigurationException("Smtp:Username");
        if (string.IsNullOrWhiteSpace(options.Password)) throw new SmtpConfigurationException("Smtp:Password");
        if (options.TimeoutSeconds is < 1 or > 60) throw new SmtpConfigurationException("Smtp:TimeoutSeconds");
        return options.Security?.Trim().ToLowerInvariant() switch
        {
            "starttls" => SecureSocketOptions.StartTls,
            "sslonconnect" => SecureSocketOptions.SslOnConnect,
            _ => throw new SmtpConfigurationException("Smtp:Security")
        };
    }

    private static MailboxAddress Address(string value, string configurationKey)
    {
        var address = value.Trim();
        if (address.Length == 0 || address.Any(char.IsControl)
            || !MailboxAddress.TryParse(address, out var parsed)
            || !string.Equals(parsed.Address, address, StringComparison.OrdinalIgnoreCase)
            || !address.Contains('@'))
            throw new SmtpConfigurationException(configurationKey);
        return parsed;
    }

    private static Uri PublicBaseUri(string? value)
    {
        if (!Uri.TryCreate(value?.Trim(), UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps || uri.UserInfo.Length != 0
            || uri.AbsolutePath != "/" || uri.Query.Length != 0 || uri.Fragment.Length != 0)
            throw new SmtpConfigurationException("Seo:PublicBaseUrl");
        return uri;
    }

    private sealed class SmtpConfigurationException(string configurationKey) : Exception
    {
        public string ConfigurationKey { get; } = configurationKey;
    }
}
