
using System;
using System.Drawing;
using System.Windows.Forms;

namespace EquipmentRental.UI
{
    public partial class frmAdminLogin : Form
    {
        private const string DemoUsername = "admin";
        private const string DemoPassword = "admin123";

        private readonly Label lblTitle = new Label();
        private readonly Label lblSubtitle = new Label();
        private readonly Label lblUsername = new Label();
        private readonly Label lblPassword = new Label();

        private readonly TextBox inputUsername = new TextBox();
        private readonly TextBox inputPassword = new TextBox();

        private readonly Button btnLogin = new Button();
        private readonly Button btnCancel = new Button();
        private readonly CheckBox chkShowPassword = new CheckBox();
        public frmAdminLogin()
        {
            BuildLoginForm();
        }

        private void BuildLoginForm()
        {
            Color maroon = Color.FromArgb(120, 0, 0);
            Color lightGray = Color.FromArgb(245, 247, 250);

            Text = "Equipment Rental - Admin Login";
            ClientSize = new Size(420, 340);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = lightGray;
            Font = new Font("Segoe UI", 10F);

            lblTitle.Text = "EQUIPMENT RENTAL MANAGEMENT";
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.ForeColor = maroon;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.SetBounds(20, 25, 380, 40);

            lblSubtitle.Text = "ADMIN LOGIN";
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitle.SetBounds(20, 65, 380, 25);

            lblUsername.Text = "Username";
            lblUsername.SetBounds(45, 110, 330, 22);

            inputUsername.Font = new Font("Segoe UI", 11F);
            inputUsername.SetBounds(45, 135, 330, 32);

            inputUsername.Font = new Font("Segoe UI", 11F);
            inputUsername.SetBounds(45, 135, 330, 32);

            lblPassword.Text = "Password";
            lblPassword.SetBounds(45, 180, 330, 22);

            inputPassword.Font = new Font("Segoe UI", 11F);
            inputPassword.UseSystemPasswordChar = true;
            inputPassword.SetBounds(45, 205, 330, 32);

            chkShowPassword.Text = "Show Password";
            chkShowPassword.AutoSize = true;
            chkShowPassword.SetBounds(45, 238, 150, 22);
            chkShowPassword.Cursor = Cursors.Hand;

            chkShowPassword.CheckedChanged += (sender, e) =>
            {
                inputPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            };

            btnLogin.Text = "LOGIN";
            btnLogin.SetBounds(45, 265, 155, 40);
            btnLogin.BackColor = maroon;
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += Login_Click;

            btnCancel.Text = "CANCEL";
            btnCancel.SetBounds(220, 265, 155, 40);
            btnCancel.BackColor = Color.White;
            btnCancel.ForeColor = maroon;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += Cancel_Click;
            Controls.AddRange(new Control[]

            {
             lblTitle,
             lblSubtitle,
             lblUsername,
             inputUsername,
             lblPassword,
             inputPassword,
             chkShowPassword,
             btnLogin,
             btnCancel
             });  


            AcceptButton = btnLogin;
            this.CancelButton = btnCancel;
        }

        private void Login_Click(object? sender, EventArgs e)
        {
            string username = inputUsername.Text.Trim();
            string password = inputPassword.Text;

            if (string.Equals(
                    username,
                    DemoUsername,
                    StringComparison.OrdinalIgnoreCase)
                && password == DemoPassword)
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show(
                    "Invalid username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                inputPassword.Clear();
                inputPassword.Focus();
            }
        }

        private void Cancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
