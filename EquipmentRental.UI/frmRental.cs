using EquipmentRental.BL;
using EquipmentRental.DL.Models;

namespace EquipmentRental.UI;

public class frmRental : Form
{
    private readonly ComboBox cboEquipment = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtCustomer = new();
    private readonly TextBox txtContact = new();
    private readonly TextBox txtEmail = new();
    private readonly NumericUpDown numQty = new() { Minimum = 1, Maximum = 300, Value = 1 };
    private readonly DateTimePicker dtpStart = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today };
    private readonly DateTimePicker dtpDue = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(1) };
    private readonly Label lblTotal = new() { Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true };
    private readonly Button btnOk = new() { Text = "Rent" };
    private readonly Button btnCancel = new() { Text = "Cancel", DialogResult = DialogResult.Cancel };
    private readonly RentalService service;

    public int EquipmentId { get; private set; }
    public string Customer { get; private set; } = "";
    public string Contact { get; private set; } = "";
    public string Email { get; private set; } = "";
    public int Quantity { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime DueDate { get; private set; }

    public frmRental(RentalService service, List<Equipment> availableItems)
    {
        this.service = service;
        UiHelper.ConfigureDialog(this, "New Rental", 460, 440);

        cboEquipment.DataSource = availableItems;

        var table = UiHelper.CreateFormTable();
        UiHelper.AddRow(table, "Equipment:", cboEquipment);
        UiHelper.AddRow(table, "Customer Name:", txtCustomer);
        UiHelper.AddRow(table, "Contact No.:", txtContact);
        UiHelper.AddRow(table, "Email (for reminder):", txtEmail);
        UiHelper.AddRow(table, "Quantity:", numQty);
        UiHelper.AddRow(table, "Rental Date:", dtpStart);
        UiHelper.AddRow(table, "Due Date:", dtpDue);
        UiHelper.AddRow(table, "Estimated Total:", lblTotal);

        Controls.Add(table);
        Controls.Add(UiHelper.CreateButtonBar(btnOk, btnCancel));

        AcceptButton = btnOk;
        CancelButton = btnCancel;

        cboEquipment.SelectedIndexChanged += (_, _) => { UpdateMaxQty(); UpdateTotal(); };
        numQty.ValueChanged += (_, _) => UpdateTotal();
        dtpStart.ValueChanged += (_, _) => UpdateTotal();
        dtpDue.ValueChanged += (_, _) => UpdateTotal();
        btnOk.Click += BtnOk_Click;

        UpdateMaxQty();
        UpdateTotal();
    }

    private Equipment? Selected => cboEquipment.SelectedItem as Equipment;

    private void UpdateMaxQty()
    {
        if (Selected != null)
            numQty.Maximum = Math.Max(300, Selected.AvailableQuantity);
    }

    private void UpdateTotal()
    {
        if (Selected == null) return;
        var total = service.ComputeRentalTotal(Selected, (int)numQty.Value, dtpStart.Value, dtpDue.Value);
        lblTotal.Text = $"₱{total:N2}  ({RentalService.CountDays(dtpStart.Value, dtpDue.Value)} day/s)";
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        if (Selected == null) return;

        if (Email.Length == 0 && txtEmail.Text.Trim().Length > 0 &&
            !ReminderService.IsValidEmail(txtEmail.Text.Trim()))
        {
            MessageBox.Show("Invalid email address.", "New Rental",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        EquipmentId = Selected.Id;
        Customer = txtCustomer.Text;
        Contact = txtContact.Text;
        Email = txtEmail.Text.Trim();
        Quantity = (int)numQty.Value;
        StartDate = dtpStart.Value.Date;
        DueDate = dtpDue.Value.Date;

        DialogResult = DialogResult.OK;
        Close();
    }
}
