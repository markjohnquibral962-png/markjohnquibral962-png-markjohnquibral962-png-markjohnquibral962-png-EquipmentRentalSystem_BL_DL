
using System.Drawing;
using System.Windows.Forms;

namespace EquipmentRental.UI
{
    public partial class frmMain
    {
        private void ApplySchoolThemeOld()
        {
            Color maroon = Color.FromArgb(128, 0, 32);
            Color gold = Color.FromArgb(212, 175, 55);
            Color lightGray = Color.FromArgb(245, 245, 245);
            Color darkGray = Color.FromArgb(55, 55, 55);

            BackColor = lightGray;
            ForeColor = darkGray;
            Font = new Font("Segoe UI", 9F);

            menuStrip1.BackColor = maroon;
            menuStrip1.ForeColor = Color.White;


            foreach (ToolStripItem item in menuStrip1.Items)
            {
                item.ForeColor = Color.White;
                item.BackColor = maroon;

                if (item is ToolStripMenuItem menuItem)
                {
                    foreach (ToolStripItem child in menuItem.DropDownItems)
                    {
                        child.ForeColor = darkGray;
                        child.BackColor = Color.White;
                    }
                }
            }


            statusStrip1.BackColor = maroon;
            statusStrip1.ForeColor = Color.White;
            lblStatus.ForeColor = Color.White;

            tabs.BackColor = lightGray;
            tabs.ForeColor = maroon;
            tabEquipment.BackColor = lightGray;
            tabRentals.BackColor = lightGray;

            pnlEq.BackColor = Color.White;
            pnlRent.BackColor = Color.White;

            txtSearch.BackColor = Color.White;
            txtSearch.ForeColor = darkGray;
            cboFilter.BackColor = Color.White;
            cboFilter.ForeColor = darkGray;

            StyleSchoolButton(btnAddEq, gold, Color.Black);
            StyleSchoolButton(btnEditEq, maroon, Color.White);
            StyleSchoolButton(btnDeleteEq, darkGray, Color.White);

            StyleSchoolButton(btnNewRental, gold, Color.Black);
            StyleSchoolButton(btnReturn, maroon, Color.White);
            StyleSchoolButton(btnDeleteRental, darkGray, Color.White);

            StyleSchoolGrid(dgvEquipment, maroon, gold);
            StyleSchoolGrid(dgvRentals, maroon, gold);
        }

        private void StyleSchoolButton(
            Button button, Color background, Color foreground)
        {
            button.BackColor = background;
            button.ForeColor = foreground;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor =
                Color.FromArgb(212, 175, 55);
            button.FlatAppearance.BorderSize = 1;
            button.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.Height = 32;
        }

        private void StyleSchoolGrid(
            DataGridView grid, Color headerColor, Color accentColor)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 38;

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor =
                Color.FromArgb(55, 55, 55);
            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(245, 225, 170);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(250, 247, 240);

            grid.RowTemplate.Height = 32;
            grid.GridColor = accentColor;
        }
    }
}
