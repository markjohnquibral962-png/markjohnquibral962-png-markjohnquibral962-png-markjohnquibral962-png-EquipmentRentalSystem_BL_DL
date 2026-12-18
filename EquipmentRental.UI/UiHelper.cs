namespace EquipmentRental.UI;

internal static class UiHelper
{
    public static TableLayoutPanel CreateFormTable()
    {
        var t = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            Padding = new Padding(16, 16, 16, 0)
        };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        return t;
    }

    public static void AddRow(TableLayoutPanel t, string label, Control c)
    {
        int row = t.RowStyles.Count;
        t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        t.RowCount = row + 1;

        c.Dock = DockStyle.Fill;
        c.Margin = new Padding(3, 6, 3, 6);

        t.Controls.Add(new Label
        {
            Text = label,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(3, 6, 14, 6)
        }, 0, row);
        t.Controls.Add(c, 1, row);
    }

    public static FlowLayoutPanel CreateButtonBar(Button ok, Button cancel)
    {
        var bar = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 54,
            Padding = new Padding(12)
        };
        ok.Width = cancel.Width = 90;
        bar.Controls.Add(cancel);
        bar.Controls.Add(ok);
        return bar;
    }

    public static void ConfigureDialog(Form f, string title, int width, int height)
    {
        f.Text = title;
        f.ClientSize = new Size(width, height);
        f.FormBorderStyle = FormBorderStyle.FixedDialog;
        f.StartPosition = FormStartPosition.CenterParent;
        f.MaximizeBox = false;
        f.MinimizeBox = false;
        f.ShowInTaskbar = false;
    }
}
