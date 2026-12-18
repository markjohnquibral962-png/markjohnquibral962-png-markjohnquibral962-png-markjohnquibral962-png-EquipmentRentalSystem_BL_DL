using System.Net.Mail;

namespace EquipmentRental.BL;

public record ReminderResult(
    int Sent,
    int Failed,
    int SkippedNoEmail,
    string? LastError = null);

/// <summary>
/// Emails customers whose rental is due tomorrow.
/// </summary>
public class ReminderService
{
    private readonly RentalService rentals;
    private readonly IEmailService email;

    public ReminderService(
        RentalService rentals,
        IEmailService email)
    {
        this.rentals = rentals;
        this.email = email;
    }

    public async Task<ReminderResult> SendDueTomorrowRemindersAsync(
        DateTime? today = null)
    {
        var tomorrow = (today ?? DateTime.Today).Date.AddDays(1);

        int sent = 0;
        int failed = 0;
        int noEmail = 0;

        string? lastError = null;

        foreach (var rental in rentals.GetActiveRentalsDueOn(tomorrow))
        {
            if (rental.ReminderSent)
                continue;

            if (!IsValidEmail(rental.Email))
            {
                noEmail++;
                continue;
            }

            var subject =
                "Reminder: Your Rented Equipment Is Due Tomorrow";

            var body =
                $"Dear {rental.CustomerName},\n\n" +
                $"This is a friendly reminder that the equipment you rented " +
                $"({rental.Quantity} x {rental.EquipmentName}) is due tomorrow, " +
                $"{rental.DueDate:MMMM dd, yyyy}.\n\n" +
                "Kindly return the equipment on or before the specified due date " +
                "to avoid incurring any late fees.\n\n" +
                "Thank you for your cooperation.\n\n" +
                "Best regards,\n" +
                "Equipment Rental Management System";

            if (await email.SendAsync(
                rental.Email.Trim(),
                subject,
                body))
            {
                rentals.MarkReminderSent(rental.Id);
                sent++;
            }
            else
            {
                failed++;
                lastError = email.LastError;
            }
        }

        return new ReminderResult(
            sent,
            failed,
            noEmail,
            lastError);
    }

    public static bool IsValidEmail(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
            return false;

        try
        {
            var m = new MailAddress(address.Trim());

            return m.Address == address.Trim()
                && m.Host.Contains('.');
        }
        catch
        {
            return false;
        }
    }
}