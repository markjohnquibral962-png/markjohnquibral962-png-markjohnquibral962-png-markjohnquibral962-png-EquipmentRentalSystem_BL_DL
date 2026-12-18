
using System;
using System.Text.Json.Serialization;

namespace EquipmentRental.DL.Models;

public class Rental
{
    public int Id { get; set; }

    public int EquipmentId { get; set; }

    // SQL Server customer reference
    public int CustomerId { get; set; }

    public string EquipmentName { get; set; } = "";

    public string CustomerName { get; set; } = "";

    public string Contact { get; set; } = "";

    public string Email { get; set; } = "";

    public int Quantity { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime DueDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    public decimal TotalCost { get; set; }

    public decimal LateFee { get; set; }

    /// <summary>
    /// True once the due-tomorrow SMS reminder has been sent.
    /// </summary>
    public bool ReminderSent { get; set; }

    [JsonIgnore]
    public string Status =>
        ReturnDate.HasValue ? "Returned"
        : DateTime.Today > DueDate.Date ? "Overdue"
        : "Active";

    /// <summary>
    /// Text displayed on the dashboard next to the due date.
    /// </summary>
    [JsonIgnore]
    public string DueIn
    {
        get
        {
            if (ReturnDate.HasValue)
                return "Returned";

            int days = (DueDate.Date - DateTime.Today).Days;

            return days switch
            {
                < 0 => $"Overdue by {-days} day(s)",
                0 => "Due today",
                1 => "Due tomorrow",
                _ => $"In {days} days"
            };
        }
    }
}
