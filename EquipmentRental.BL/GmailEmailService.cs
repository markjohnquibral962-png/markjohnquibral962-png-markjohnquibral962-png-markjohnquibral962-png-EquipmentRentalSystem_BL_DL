using System.Net;
using System.Net.Mail;

namespace EquipmentRental.BL;

/// <summary>
/// Sends email through Gmail's SMTP server.
/// </summary>
public class GmailEmailService : IEmailService
{
    private readonly EmailSettings settings;

    public string? LastError { get; private set; }

    public GmailEmailService(EmailSettings settings)
    {
        this.settings = settings;
    }

    public async Task<bool> SendAsync(
        string toAddress,
        string subject,
        string body)
    {
        try
        {
            using var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(
                    settings.GmailAddress,
                    settings.AppPassword.Replace(" ", "")),
                Timeout = 20000
            };

            using var mail = new MailMessage
            {
                From = new MailAddress(
                    settings.GmailAddress,
                    settings.DisplayName),

                Subject = subject,
                Body = body,
                IsBodyHtml = false
            };

            mail.To.Add(toAddress);

            await client.SendMailAsync(mail);

            LastError = null;
            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.InnerException != null
                ? ex.Message + " | " + ex.InnerException.Message
                : ex.Message;

            return false;
        }
    }
}