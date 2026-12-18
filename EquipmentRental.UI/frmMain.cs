using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using EquipmentRental.BL;
using EquipmentRental.DL.Models;
using System.Threading.Tasks;

namespace EquipmentRental.UI;

public partial class frmMain : Form
{
    private readonly RentalService service;

    private Label lblTotalEquipment = new();
    private Label lblAvailableEquipment = new();
    private Label lblActiveRentals = new();
    private Label lblOverdueRentals = new();
    private readonly Label lblRentalNotifications = new();

    private ReminderService? reminderService;
    private readonly System.Windows.Forms.Timer reminderTimer = new() { Interval = 60 * 60 * 1000 }; // every hour
    private bool reminderRunning;
    private bool reminderCheckedOnce;
    private bool failureShown;

    public frmMain(RentalService service)
    {
        this.service = service;
        InitializeComponent();
    }

    private void ApplySchoolTheme()
    {
        Color maroon = Color.FromArgb(120, 0, 0);        // #780000
        Color gold = Color.FromArgb(249, 201, 40);       // #F9C928
        Color lightGray = Color.FromArgb(240, 243, 248); // #F0F3F8
        Color white = Color.White;                       // #FFFFFF
        Color darkText = Color.FromArgb(45, 45, 45);

        BackColor = lightGray;
        ForeColor = darkText;
        Font = new Font("Segoe UI", 10F);
        StartPosition = FormStartPosition.CenterScreen;

        menuStrip1.BackColor = maroon;
        menuStrip1.ForeColor = white;
        foreach (ToolStripItem item in menuStrip1.Items)
        {
            item.BackColor = maroon;
            item.ForeColor = white;

            if (item is ToolStripMenuItem menuItem)
            {
                foreach (ToolStripItem subItem in menuItem.DropDownItems)
                {
                    subItem.BackColor = white;
                    subItem.ForeColor = darkText;
                }
            }
        }

        statusStrip1.BackColor = maroon;
        statusStrip1.ForeColor = white;
        lblStatus.ForeColor = white;

        StyleControls(this, maroon, gold, lightGray, white, darkText);
        StyleGrid(dgvEquipment, maroon, lightGray, white, darkText);
        StyleGrid(dgvRentals, maroon, lightGray, white, darkText);

        FormatRentalsGrid();
        ColorRentalRows();
    }

    private void StyleGrid(
        DataGridView grid,
        Color maroon,
        Color lightGray,
        Color white,
        Color darkText)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = white;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Color.FromArgb(220, 225, 233);

        grid.ColumnHeadersDefaultCellStyle.BackColor = maroon;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = white;
        grid.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 10F, FontStyle.Bold);

        grid.DefaultCellStyle.BackColor = white;
        grid.DefaultCellStyle.ForeColor = darkText;
        grid.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(255, 235, 170);
        grid.DefaultCellStyle.SelectionForeColor = darkText;

        grid.AlternatingRowsDefaultCellStyle.BackColor = lightGray;
    }

    private void StyleControls(
        Control parent,
        Color maroon,
        Color gold,
        Color lightGray,
        Color white,
        Color darkText)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is Button button)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.BackColor = maroon;
                button.ForeColor = white;
                button.Font = new Font(
                    "Segoe UI", 9.5F, FontStyle.Bold);
                button.Cursor = Cursors.Hand;
                button.Padding = new Padding(6, 0, 6, 0);

                if (button.Name == "btnAddEq" ||
                    button.Name == "btnNewRental")
                {
                    button.BackColor = gold;
                    button.ForeColor = Color.Black;
                }

                if (button.Text.StartsWith("DUE", StringComparison.OrdinalIgnoreCase))
                {
                    button.AutoSize = false;
                    button.Width = 135;
                }
            }
            else if (control is TextBox textBox)
            {
                textBox.BackColor = white;
                textBox.ForeColor = darkText;
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is ComboBox comboBox)
            {
                comboBox.BackColor = white;
                comboBox.ForeColor = darkText;
                comboBox.FlatStyle = FlatStyle.Flat;
            }
            else if (control is Label label)
            {
                label.ForeColor = darkText;
                label.Font = new Font("Segoe UI", 9.5F);
            }
            else if (control is Panel || control is TabPage)
            {
                control.BackColor =
                    (control.Name == "pnlEq" || control.Name == "pnlRent")
                        ? white
                        : lightGray;
            }

            if (control.HasChildren)
            {
                StyleControls(
                    control, maroon, gold, lightGray, white, darkText);
            }
        }
    }

    // RENTAL NOTIFICATION BANNER
    private void SetupRentalNotificationBanner()
    {
        lblRentalNotifications.Name = "lblRentalNotifications";
        lblRentalNotifications.Dock = DockStyle.Bottom;
        lblRentalNotifications.Height = 34;
        lblRentalNotifications.TextAlign = ContentAlignment.MiddleLeft;
        lblRentalNotifications.Padding = new Padding(10, 0, 5, 0);
        lblRentalNotifications.Font =
            new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRentalNotifications.BackColor =
            Color.FromArgb(255, 244, 206);
        lblRentalNotifications.ForeColor =
            Color.FromArgb(120, 0, 0);
        lblRentalNotifications.AutoEllipsis = true;

        pnlRent.Height = 86;
        pnlRent.Controls.Add(lblRentalNotifications);
        lblRentalNotifications.BringToFront();
    }

    private void UpdateRentalNotificationBanner()
    {
        var notificationService = new RentalNotificationService();
        var notifications = notificationService.GetNotifications(service);

        lblRentalNotifications.Text = notifications.Count == 0
            ? "No rentals due today or tomorrow."
            : "  " + string.Join("     |     ", notifications);
    }

    // UI EVENTS
    private void txtSearch_TextChanged(object? sender, EventArgs e)
        => RefreshEquipment();

    private void cboFilter_SelectedIndexChanged(object? sender, EventArgs e)
        => RefreshRentals();

    private void dgvEquipment_CellDoubleClick(
        object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            EditEquipment();
    }

    private void dgvRentals_DataBindingComplete(
        object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        FormatRentalsGrid();
        ColorRentalRows();
        dgvRentals.ClearSelection();
    }

    private void btnAddEq_Click(object? sender, EventArgs e)
        => AddEquipment();

    private void btnEditEq_Click(object? sender, EventArgs e)
        => EditEquipment();

    private void btnDeleteEq_Click(object? sender, EventArgs e)
        => DeleteEquipment();

    private void btnNewRental_Click(object? sender, EventArgs e)
        => NewRental();

    private void btnReturn_Click(object? sender, EventArgs e)
        => ReturnItem();

    private void btnDeleteRental_Click(object? sender, EventArgs e)
        => DeleteRental();

    private void mSave_Click(object? sender, EventArgs e)
        => Run(() => service.Save(), "Saved.");

    private void mOpenFolder_Click(object? sender, EventArgs e)
        => OpenDataFolder();

    private void mExit_Click(object? sender, EventArgs e)
        => Close();

    private void mAbout_Click(object? sender, EventArgs e)
        => ShowAbout();

    // RENTAL ROW COLORS & COLUMN FORMATTING
    private void ColorRentalRows()
    {
        foreach (DataGridViewRow row in dgvRentals.Rows)
        {
            if (row.IsNewRow || row.DataBoundItem is not Rental rental)
                continue;

            int daysLeft = (rental.DueDate.Date - DateTime.Today).Days;

            row.DefaultCellStyle.BackColor = rental.Status switch
            {
                "Overdue" => Color.MistyRose,
                "Returned" => Color.Honeydew,
                _ when daysLeft == 0 => Color.FromArgb(255, 224, 178),   // due today
                _ when daysLeft == 1 => Color.FromArgb(255, 244, 206),   // due tomorrow
                _ => Color.White
            };

            row.DefaultCellStyle.ForeColor = Color.Black;
        }
    }

    private void FormatRentalsGrid()
    {
        if (dgvRentals.Columns.Count == 0) return;

        dgvRentals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        dgvRentals.ScrollBars = ScrollBars.Both;

        SetColumn("Id", 45, DataGridViewContentAlignment.MiddleLeft, "Id");
        SetColumn("EquipmentId", 75, DataGridViewContentAlignment.MiddleLeft, "Equip ID");
        SetColumn("EquipmentName", 150, DataGridViewContentAlignment.MiddleLeft, "EquipmentName");
        SetColumn("CustomerName", 140, DataGridViewContentAlignment.MiddleLeft, "CustomerName");
        SetColumn("Contact", 115, DataGridViewContentAlignment.MiddleLeft, "Contact");
        SetColumn("Email", 170, DataGridViewContentAlignment.MiddleLeft, "Email");
        SetColumn("Quantity", 60, DataGridViewContentAlignment.MiddleLeft, "Qty");
        SetColumn("StartDate", 120, DataGridViewContentAlignment.MiddleLeft, "StartDate", "dd/MM/yyyy");
        SetColumn("DueDate", 120, DataGridViewContentAlignment.MiddleLeft, "Due Date", "MMM dd, yyyy");
        SetColumn("ReturnDate", 120, DataGridViewContentAlignment.MiddleLeft, "ReturnDate", "dd/MM/yyyy");
        SetColumn("TotalCost", 95, DataGridViewContentAlignment.MiddleRight, "TotalCost");
        SetColumn("LateFee", 85, DataGridViewContentAlignment.MiddleRight, "LateFee");
        SetColumn("Status", 95, DataGridViewContentAlignment.MiddleLeft, "Status");
        SetColumn("DueIn", 140, DataGridViewContentAlignment.MiddleLeft, "Due In");

        // hide internal flag, and put Due Date + Due In right after the customer's contact number
        if (dgvRentals.Columns.Contains("ReminderSent"))
            dgvRentals.Columns["ReminderSent"]!.Visible = false;

        int pos = 0;
        foreach (var name in new[] { "Id", "EquipmentId", "EquipmentName", "CustomerName", "Contact", "Email",
                                     "DueDate", "DueIn", "Quantity", "StartDate", "ReturnDate",
                                     "TotalCost", "LateFee", "Status" })
        {
            if (dgvRentals.Columns.Contains(name))
                dgvRentals.Columns[name]!.DisplayIndex = pos++;
        }

        if (dgvRentals.Columns.Contains("DueDate"))
            dgvRentals.Columns["DueDate"]!.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);
    }

    private void SetColumn(
        string columnName,
        int width,
        DataGridViewContentAlignment alignment,
        string? headerText = null,
        string? format = null)
    {
        if (!dgvRentals.Columns.Contains(columnName))
            return;

        var col = dgvRentals.Columns[columnName];
        if (col is null) return;

        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

        if (!string.IsNullOrEmpty(headerText))
            col.HeaderText = headerText;

        if (width > 0)
            col.Width = width;

        var cellStyle = col.DefaultCellStyle ?? new DataGridViewCellStyle();
        cellStyle.Alignment = alignment;

        if (!string.IsNullOrEmpty(format))
            cellStyle.Format = format;

        col.DefaultCellStyle = cellStyle;
    }

    // HELPERS
    private void Run(Action action, string? successMessage = null)
    {
        try
        {
            action();
            RefreshAll();

            if (successMessage != null)
                lblStatus.Text = successMessage;
        }
        catch (BusinessRuleException ex)
        {
            MessageBox.Show(
                ex.Message, "Cannot Continue",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void Info(string message)
        => MessageBox.Show(
            message, "Equipment Rental",
            MessageBoxButtons.OK, MessageBoxIcon.Information);

    private static bool Confirm(
        string message, string title = "Confirm")
        => MessageBox.Show(
            message, title,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;

    private Equipment? SelectedEquipment()
        => dgvEquipment.CurrentRow?.DataBoundItem as Equipment;

    private Rental? SelectedRental()
        => dgvRentals.CurrentRow?.DataBoundItem as Rental;

    // REFRESH
    private void RefreshAll()
    {
        RefreshEquipment();
        RefreshRentals();
    }

    private void RefreshEquipment()
    {
        dgvEquipment.DataSource =
            new BindingList<Equipment>(
                service.GetEquipment(txtSearch.Text));

        dgvEquipment.ClearSelection();
        UpdateSummary();
    }

    private void RefreshRentals()
    {
        var filter = cboFilter.SelectedItem?.ToString() ?? "All";

        dgvRentals.DataSource =
            new BindingList<Rental>(
                service.GetRentals(filter));

        FormatRentalsGrid();
        ColorRentalRows();
        dgvRentals.ClearSelection();
        UpdateSummary();
        UpdateRentalNotificationBanner();
    }

    private void UpdateSummary()
    {
        var summary = service.GetSummary();

        lblStatus.Text =
            $"Equipment: {summary.EquipmentCount}   |   " +
            $"Active rentals: {summary.ActiveRentals}   |   " +
            $"Overdue: {summary.OverdueRentals}   |   " +
            $"Data: {service.DataFilePath}";
    }

    // EQUIPMENT
    private void AddEquipment()
    {
        using var form = new frmEquipment();

        if (form.ShowDialog(this) != DialogResult.OK ||
            form.Result == null)
            return;

        Run(() => service.AddEquipment(form.Result));
    }

    private void EditEquipment()
    {
        var selected = SelectedEquipment();

        if (selected == null)
        {
            Info("Select an equipment first.");
            return;
        }

        using var form = new frmEquipment(selected);

        if (form.ShowDialog(this) != DialogResult.OK ||
            form.Result == null)
            return;

        Run(() =>
            service.UpdateEquipment(selected.Id, form.Result));
    }

    private void DeleteEquipment()
    {
        var selected = SelectedEquipment();

        if (selected == null)
        {
            Info("Select an equipment first.");
            return;
        }

        if (!Confirm($"Delete \"{selected.Name}\"?"))
            return;

        Run(() => service.DeleteEquipment(selected.Id));
    }

    // RENTALS
    private void NewRental()
    {
        var available = service.GetAvailableEquipment();

        if (available.Count == 0)
        {
            Info("No equipment is available for rent.");
            return;
        }

        using var form = new frmRental(service, available);

        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        Run(() => service.CreateRental(
            form.EquipmentId,
            form.Customer,
            form.Contact,
            form.Quantity,
            form.StartDate,
            form.DueDate,
            form.Email));

        _ = RunRemindersAsync();   // send the reminder right away if it is already due tomorrow
    }

    private void ReturnItem()
    {
        var rental = SelectedRental();

        if (rental == null)
        {
            Info("Select a rental first.");
            return;
        }

        if (rental.ReturnDate.HasValue)
        {
            Info("This item was already returned.");
            return;
        }

        var fee = service.ComputeLateFee(rental, out int lateDays);

        var message =
            $"Return {rental.Quantity} x {rental.EquipmentName} " +
            $"from {rental.CustomerName}?";

        if (lateDays > 0)
            message +=
                $"\n\nLate by {lateDays} day(s). " +
                $"Late fee: ₱{fee:N2}";

        if (!Confirm(message, "Confirm Return"))
            return;

        Run(() => service.ReturnRental(rental.Id));
    }

    private void DeleteRental()
    {
        var rental = SelectedRental();

        if (rental == null)
        {
            Info("Select a rental first.");
            return;
        }

        if (!Confirm("Delete this rental record?"))
            return;

        Run(() => service.DeleteRental(rental.Id));
    }

    // OTHER ACTIONS
    private void OpenDataFolder()
    {
        try
        {
            Directory.CreateDirectory(service.DataFolder);

            Process.Start(new ProcessStartInfo
            {
                FileName = service.DataFolder,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowAbout()
    {
        MessageBox.Show(
            "Equipment Rental Management System\n" +
            "Version 1.0\n\n" +
            "Layers: UI (WinForms) -> BL -> DL (JSON)\n\n" +
            "Data file:\n" + service.DataFilePath,
            "About",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void frmMain_Load(object sender, EventArgs e)
    {
        if (cboFilter.Items.Count > 0 && cboFilter.SelectedIndex < 0)
            cboFilter.SelectedIndex = 0;

        ApplySchoolTheme();
        SetupRentalNotificationBanner();
        RefreshAll();
        SetupEmailReminders();
    }

    // EMAIL REMINDERS
    private void SetupEmailReminders()
    {
        var settings = EmailSettings.Load(Path.Combine(service.DataFolder, "email_settings.json"));
        if (!settings.IsConfigured)
        {
            // reminders stay off until Enabled = true and the Gmail details are filled in
            lblStatus.Text = "Email reminders are OFF. Fill in email_settings.json in: " + service.DataFolder;
            return;
        }

        reminderService = new ReminderService(service, new GmailEmailService(settings));
        reminderTimer.Tick += async (_, _) => await RunRemindersAsync();
        reminderTimer.Start();
        _ = RunRemindersAsync();   // also check right when the app opens
    }

    private async Task RunRemindersAsync()
    {
        if (reminderService == null || reminderRunning) return;
        reminderRunning = true;
        try
        {
            var result = await reminderService.SendDueTomorrowRemindersAsync();
            if (result.Sent > 0 || result.Failed > 0 || result.SkippedNoEmail > 0)
            {
                RefreshRentals();
                lblStatus.Text =
                    $"Email reminders: {result.Sent} sent, {result.Failed} failed, " +
                    $"{result.SkippedNoEmail} without valid email.";

                if (result.Failed > 0 && !failureShown)
                {
                    failureShown = true;
                    MessageBox.Show(
                        "Could not send the email reminder.\n\nReason:\n" +
                        (result.LastError ?? "Unknown error"),
                        "Email Reminder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else if (!reminderCheckedOnce)
            {
                lblStatus.Text = "Email reminders are ON. No rentals due tomorrow that need a reminder.";
            }
            reminderCheckedOnce = true;
        }
        finally
        {
            reminderRunning = false;
        }
    }

    private void dgvEquipment_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
    }

    private void dgvRentals_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
    }
}
