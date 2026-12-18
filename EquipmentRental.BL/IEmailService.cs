namespace EquipmentRental.BL;

public interface IEmailService
{
    /// <summary>
    /// Returns true if the email was accepted by the mail server.
    /// </summary>
    Task<bool> SendAsync(
        string toAddress,
        string subject,
        string body);

    /// <summary>
    /// Reason of the last failed send.
    /// </summary>
    string? LastError { get; }
}