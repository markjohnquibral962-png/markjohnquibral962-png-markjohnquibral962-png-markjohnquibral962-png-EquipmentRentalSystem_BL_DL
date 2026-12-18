using EquipmentRental.DL.Models;

namespace EquipmentRental.UI;

public class frmEquipment : Form
{
    private readonly TextBox txtName = new();
    private readonly ComboBox cboCategory = new() { DropDownStyle = ComboBoxStyle.DropDown };
    private readonly NumericUpDown numRate = new() { DecimalPlaces = 2, Maximum = 1_000_000, Minimum = 0 };
    private readonly NumericUpDown numQty = new() { Minimum = 1, Maximum = 10_000, Value = 1 };
    private readonly ComboBox cboCondition = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button btnOk = new() { Text = "Save" };
    private readonly Button btnCancel = new() { Text = "Cancel", DialogResult = DialogResult.Cancel };

    /// <summary>The values typed by the user. Validation rules are enforced by the BL.</summary>
    public Equipment? Result { get; private set; }

    public frmEquipment(Equipment? existing = null)
    {
        UiHelper.ConfigureDialog(this, existing == null ? "Add Equipment" : "Edit Equipment", 420, 280);

        cboCategory.Items.AddRange(new object[] { "Power Tools", "Construction", "Audio/Visual", "Camera", "Event", "Other" });
        cboCondition.Items.AddRange(new object[] { "Excellent", "Good", "Fair", "Needs Repair" });
        cboCondition.SelectedItem = "Good";

        var table = UiHelper.CreateFormTable();
        UiHelper.AddRow(table, "Name:", txtName);
        UiHelper.AddRow(table, "Category:", cboCategory);
        UiHelper.AddRow(table, "Daily Rate (₱):", numRate);
        UiHelper.AddRow(table, "Total Quantity:", numQty);
        UiHelper.AddRow(table, "Condition:", cboCondition);

        Controls.Add(table);
        Controls.Add(UiHelper.CreateButtonBar(btnOk, btnCancel));

        AcceptButton = btnOk;
        CancelButton = btnCancel;
        btnOk.Click += (_, _) =>
        {
            Result = new Equipment
            {
                Name = txtName.Text,
                Category = cboCategory.Text,
                DailyRate = numRate.Value,
                TotalQuantity = (int)numQty.Value,
                Condition = cboCondition.SelectedItem?.ToString() ?? "Good"
            };
            DialogResult = DialogResult.OK;
            Close();
        };

        if (existing != null)
        {
            txtName.Text = existing.Name;
            cboCategory.Text = existing.Category;
            numRate.Value = existing.DailyRate;
            numQty.Value = Math.Max(1, existing.TotalQuantity);
            cboCondition.SelectedItem = existing.Condition;
        }
    }
}
