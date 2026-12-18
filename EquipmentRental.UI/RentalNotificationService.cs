
using System;
using System.Collections.Generic;
using System.Linq;
using EquipmentRental.BL;
using EquipmentRental.DL.Models;

namespace EquipmentRental.UI
{
    public class RentalNotificationService
    {
        public List<string> GetNotifications(
            RentalService service,
            DateTime? currentDate = null)
        {
            DateTime today = (currentDate ?? DateTime.Today).Date;
            var notifications = new List<string>();

            var rentals = service.GetRentals("All");

            foreach (Rental rental in rentals)
            {
                // Huwag mag-notify kung naibalik na ang equipment.
                if (rental.ReturnDate.HasValue)
                    continue;

                DateTime dueDate = rental.DueDate.Date;

                if (dueDate == today.AddDays(1))
                {
                    notifications.Add(
                        $"DUE TOMORROW: {rental.CustomerName} - " +
                        $"{rental.EquipmentName}. " +
                        $"Return date: {dueDate:MMMM dd, yyyy}.");
                }
                else if (dueDate == today)
                {
                    notifications.Add(
                        $"DUE TODAY: {rental.CustomerName} - " +
                        $"{rental.EquipmentName}. " +
                        $"Please check the equipment return.");
                }
            }

            return notifications;
        }
    }
}
