
using System;
using System.Data;
using EquipmentRental.DL.Models;
using Microsoft.Data.SqlClient;

namespace EquipmentRental.DL.Repositories;

public sealed class SqlDataRepository : IDataRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public SqlDataRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory
            ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public string Location { get; set; } = "EquipmentRentalDb";

    public AppData Load()
    {
        var data = new AppData();

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        // Load Equipment
        const string equipmentSql = @"
            SELECT Id, Name, Category, DailyRate, TotalQuantity,
                   AvailableQuantity, [Condition]
            FROM dbo.Equipment
            ORDER BY Id;";

        using (var cmd = new SqlCommand(equipmentSql, conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                data.Equipment.Add(new Equipment
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.IsDBNull(reader.GetOrdinal("Name"))
                        ? "" : reader.GetString(reader.GetOrdinal("Name")),
                    Category = reader.IsDBNull(reader.GetOrdinal("Category"))
                        ? "" : reader.GetString(reader.GetOrdinal("Category")),
                    DailyRate = reader.GetDecimal(reader.GetOrdinal("DailyRate")),
                    TotalQuantity = reader.GetInt32(reader.GetOrdinal("TotalQuantity")),
                    AvailableQuantity = reader.GetInt32(reader.GetOrdinal("AvailableQuantity")),
                    Condition = reader.IsDBNull(reader.GetOrdinal("Condition"))
                        ? "Good" : reader.GetString(reader.GetOrdinal("Condition"))
                });
            }
        }

        // Load Rentals, including CustomerId
        const string rentalSql = @"
            SELECT Id, EquipmentId, CustomerId, EquipmentName,
                   CustomerName, Contact, Email, Quantity,
                   StartDate, DueDate, ReturnDate,
                   TotalCost, LateFee, ReminderSent
            FROM dbo.Rentals
            ORDER BY Id;";

        using (var cmd = new SqlCommand(rentalSql, conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                data.Rentals.Add(new Rental
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    EquipmentId = reader.GetInt32(reader.GetOrdinal("EquipmentId")),
                    CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                    EquipmentName = reader.IsDBNull(reader.GetOrdinal("EquipmentName"))
                        ? "" : reader.GetString(reader.GetOrdinal("EquipmentName")),
                    CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName"))
                        ? "" : reader.GetString(reader.GetOrdinal("CustomerName")),
                    Contact = reader.IsDBNull(reader.GetOrdinal("Contact"))
                        ? "" : reader.GetString(reader.GetOrdinal("Contact")),
                    Email = reader.IsDBNull(reader.GetOrdinal("Email"))
                        ? "" : reader.GetString(reader.GetOrdinal("Email")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                    StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                    DueDate = reader.GetDateTime(reader.GetOrdinal("DueDate")),
                    ReturnDate = reader.IsDBNull(reader.GetOrdinal("ReturnDate"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("ReturnDate")),
                    TotalCost = reader.GetDecimal(reader.GetOrdinal("TotalCost")),
                    LateFee = reader.GetDecimal(reader.GetOrdinal("LateFee")),
                    ReminderSent = reader.GetBoolean(reader.GetOrdinal("ReminderSent"))
                });
            }
        }

        return data;
    }

    public void Save(AppData data)
    {
        if (data is null)
            throw new ArgumentNullException(nameof(data));

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        using var tx = conn.BeginTransaction();

        try
        {
            // Save Equipment
            foreach (var item in data.Equipment)
            {
                if (item.Id <= 0)
                {
                    const string insertSql = @"
                        INSERT INTO dbo.Equipment
                            (Name, Category, DailyRate, TotalQuantity,
                             AvailableQuantity, Status, CreatedAt, [Condition])
                        OUTPUT INSERTED.Id
                        VALUES
                            (@Name, @Category, @DailyRate, @TotalQuantity,
                             @AvailableQuantity,
                             CASE WHEN @AvailableQuantity > 0
                                  THEN N'Available'
                                  ELSE N'Unavailable' END,
                             SYSDATETIME(), @Condition);";

                    using var cmd = new SqlCommand(insertSql, conn, tx);
                    AddEquipmentParameters(cmd, item);

                    item.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
                else
                {
                    const string updateSql = @"
                        UPDATE dbo.Equipment
                        SET Name = @Name,
                            Category = @Category,
                            DailyRate = @DailyRate,
                            TotalQuantity = @TotalQuantity,
                            AvailableQuantity = @AvailableQuantity,
                            Status = CASE WHEN @AvailableQuantity > 0
                                          THEN N'Available'
                                          ELSE N'Unavailable' END,
                            [Condition] = @Condition
                        WHERE Id = @Id;";

                    using var cmd = new SqlCommand(updateSql, conn, tx);
                    cmd.Parameters.AddWithValue("@Id", item.Id);
                    AddEquipmentParameters(cmd, item);

                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException(
                            $"Equipment record with ID {item.Id} was not found.");
                }
            }

            // Save Rentals
            foreach (var rental in data.Rentals)
            {
                // Find an existing customer or create one before saving.
                rental.CustomerId = EnsureCustomerId(conn, tx, rental);

                if (rental.Id <= 0)
                {
                    const string insertSql = @"
                        INSERT INTO dbo.Rentals
                            (EquipmentId, CustomerId, EquipmentName,
                             CustomerName, Contact, Email, Quantity,
                             StartDate, DueDate, ReturnDate,
                             TotalCost, LateFee, ReminderSent)
                        OUTPUT INSERTED.Id
                        VALUES
                            (@EquipmentId, @CustomerId, @EquipmentName,
                             @CustomerName, @Contact, @Email, @Quantity,
                             @StartDate, @DueDate, @ReturnDate,
                             @TotalCost, @LateFee, @ReminderSent);";

                    using var cmd = new SqlCommand(insertSql, conn, tx);
                    AddRentalParameters(cmd, rental);

                    rental.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
                else
                {
                    const string updateSql = @"
                        UPDATE dbo.Rentals
                        SET EquipmentId = @EquipmentId,
                            CustomerId = @CustomerId,
                            EquipmentName = @EquipmentName,
                            CustomerName = @CustomerName,
                            Contact = @Contact,
                            Email = @Email,
                            Quantity = @Quantity,
                            StartDate = @StartDate,
                            DueDate = @DueDate,
                            ReturnDate = @ReturnDate,
                            TotalCost = @TotalCost,
                            LateFee = @LateFee,
                            ReminderSent = @ReminderSent
                        WHERE Id = @Id;";

                    using var cmd = new SqlCommand(updateSql, conn, tx);
                    cmd.Parameters.AddWithValue("@Id", rental.Id);
                    AddRentalParameters(cmd, rental);

                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException(
                            $"Rental record with ID {rental.Id} was not found.");
                }
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    private static int EnsureCustomerId(
        SqlConnection conn,
        SqlTransaction tx,
        Rental rental)
    {
        if (string.IsNullOrWhiteSpace(rental.CustomerName))
        {
            throw new InvalidOperationException(
                "Customer name is required before saving a rental.");
        }

        // First, validate the CustomerId already supplied by the application.
        if (rental.CustomerId > 0)
        {
            using var idCmd = new SqlCommand(
                "SELECT Id FROM dbo.Customers WHERE Id = @Id;",
                conn, tx);

            idCmd.Parameters.Add("@Id", SqlDbType.Int).Value = rental.CustomerId;

            var existingId = idCmd.ExecuteScalar();

            if (existingId != null && existingId != DBNull.Value)
                return Convert.ToInt32(existingId);
        }

        // Match by email when available.
        if (!string.IsNullOrWhiteSpace(rental.Email))
        {
            using var emailCmd = new SqlCommand(
                @"SELECT TOP (1) Id
                  FROM dbo.Customers
                  WHERE Email = @Email
                  ORDER BY Id;",
                conn, tx);

            emailCmd.Parameters.Add("@Email", SqlDbType.NVarChar, 255)
                .Value = rental.Email.Trim();

            var result = emailCmd.ExecuteScalar();

            if (result != null && result != DBNull.Value)
                return Convert.ToInt32(result);
        }

        // Otherwise, match by phone number.
        if (!string.IsNullOrWhiteSpace(rental.Contact))
        {
            using var phoneCmd = new SqlCommand(
                @"SELECT TOP (1) Id
                  FROM dbo.Customers
                  WHERE Phone = @Phone
                  ORDER BY Id;",
                conn, tx);

            phoneCmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 50)
                .Value = rental.Contact.Trim();

            var result = phoneCmd.ExecuteScalar();

            if (result != null && result != DBNull.Value)
                return Convert.ToInt32(result);
        }

        // No match: create a customer record.
        const string insertCustomerSql = @"
            INSERT INTO dbo.Customers
                (FullName, Email, Phone, Address, CreatedAt)
            OUTPUT INSERTED.Id
            VALUES
                (@FullName, @Email, @Phone, @Address, SYSDATETIME());";

        using var insertCmd = new SqlCommand(insertCustomerSql, conn, tx);

        insertCmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 255)
            .Value = rental.CustomerName.Trim();

        insertCmd.Parameters.Add("@Email", SqlDbType.NVarChar, 255)
            .Value = string.IsNullOrWhiteSpace(rental.Email)
                ? DBNull.Value : rental.Email.Trim();

        insertCmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 50)
            .Value = string.IsNullOrWhiteSpace(rental.Contact)
                ? DBNull.Value : rental.Contact.Trim();

        insertCmd.Parameters.Add("@Address", SqlDbType.NVarChar, -1)
            .Value = DBNull.Value;

        return Convert.ToInt32(insertCmd.ExecuteScalar());
    }

    private static void AddEquipmentParameters(SqlCommand cmd, Equipment item)
    {
        cmd.Parameters.AddWithValue("@Name", item.Name ?? "");
        cmd.Parameters.AddWithValue("@Category", item.Category ?? "");
        cmd.Parameters.AddWithValue("@DailyRate", item.DailyRate);
        cmd.Parameters.AddWithValue("@TotalQuantity", item.TotalQuantity);
        cmd.Parameters.AddWithValue("@AvailableQuantity", item.AvailableQuantity);
        cmd.Parameters.AddWithValue(
            "@Condition",
            string.IsNullOrWhiteSpace(item.Condition) ? "Good" : item.Condition);
    }

    private static void AddRentalParameters(SqlCommand cmd, Rental rental)
    {
        cmd.Parameters.AddWithValue("@EquipmentId", rental.EquipmentId);
        cmd.Parameters.AddWithValue("@CustomerId", rental.CustomerId);
        cmd.Parameters.AddWithValue("@EquipmentName", rental.EquipmentName ?? "");
        cmd.Parameters.AddWithValue("@CustomerName", rental.CustomerName ?? "");

        cmd.Parameters.AddWithValue("@Contact",
            string.IsNullOrWhiteSpace(rental.Contact)
                ? DBNull.Value : rental.Contact);

        cmd.Parameters.AddWithValue("@Email",
            string.IsNullOrWhiteSpace(rental.Email)
                ? DBNull.Value : rental.Email);

        cmd.Parameters.AddWithValue("@Quantity", rental.Quantity);
        cmd.Parameters.AddWithValue("@StartDate", rental.StartDate);
        cmd.Parameters.AddWithValue("@DueDate", rental.DueDate);

        cmd.Parameters.AddWithValue("@ReturnDate",
            (object?)rental.ReturnDate ?? DBNull.Value);

        cmd.Parameters.AddWithValue("@TotalCost", rental.TotalCost);
        cmd.Parameters.AddWithValue("@LateFee", rental.LateFee);
        cmd.Parameters.AddWithValue("@ReminderSent", rental.ReminderSent);
    }
}
