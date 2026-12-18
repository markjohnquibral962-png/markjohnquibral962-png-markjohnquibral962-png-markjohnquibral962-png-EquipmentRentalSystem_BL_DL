
using EquipmentRental.BL;
using EquipmentRental.DL;
using EquipmentRental.DL.Repositories;

namespace EquipmentRental.UI;

internal static class Program
{
    private const string ConnectionString =
        @"Server=LAPTOP-0SQTA1RG\SQLEXPRESS;" +
        "Database=EquipmentRentalDb;" +
        "Integrated Security=True;" +
        "TrustServerCertificate=True;";

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        RentalService service;

        try
        {
            var connectionFactory = 
                new DbConnectionFactory(ConnectionString);

            IDataRepository repo =
                new SqlDataRepository(connectionFactory);

            service = new RentalService(repo);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not connect to the database.\n\n" + ex.Message,
                "Database Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            return;
        }

        using (var login = new frmAdminLogin())
        {
            if (login.ShowDialog() != DialogResult.OK)
                return;
        }

        Application.Run(new frmMain(service));
    }
}
