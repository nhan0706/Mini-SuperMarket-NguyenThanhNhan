namespace MiniSupermarket.WinForms;

internal static class DirectoryLayout
{
    internal static void Arrange(Form page, Label title, DataGridView list, Control[] filters, Control[] fields, Button[] commands)
    {
        page.SuspendLayout();
        page.Controls.Clear();
        title.Dispose();
        page.BackColor = SystemColors.Window;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(12)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var toolbar = new FlowLayoutPanel
        {
            AutoSize = true, Dock = DockStyle.Fill, MinimumSize = new Size(0, 35), Margin = new Padding(0, 0, 0, 8)
        };
        foreach (var control in filters)
        {
            control.Margin = new Padding(0, control is Button ? 1 : 7, 6, 2);
            if (control is TextBox search) search.Width = 190;
            toolbar.Controls.Add(control);
        }

        var columns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        list.Dock = DockStyle.Fill;
        list.Margin = Padding.Empty;
        list.BackgroundColor = SystemColors.Window;
        list.RowHeadersVisible = false;

        var editorHost = new Panel { AutoScroll = true, Dock = DockStyle.Fill, Margin = new Padding(12, 0, 0, 0) };
        var editor = new TableLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1,
            Padding = new Padding(0, 0, 4, 0)
        };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (var control in fields)
        {
            var row = editor.RowCount++;
            editor.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            control.Dock = DockStyle.Fill;
            control.Margin = control is Label ? new Padding(0, 4, 0, 3) : new Padding(0, 0, 0, 6);
            editor.Controls.Add(control, 0, row);
        }

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0, 6, 0, 0)
        };
        foreach (var button in commands)
        {
            button.AutoSize = true;
            button.MinimumSize = new Size(64, 32);
            button.Margin = new Padding(0, 0, 5, 5);
            buttons.Controls.Add(button);
        }
        var lastRow = editor.RowCount++;
        editor.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        editor.Controls.Add(buttons, 0, lastRow);

        editorHost.Controls.Add(editor);
        columns.Controls.Add(list, 0, 0);
        columns.Controls.Add(editorHost, 1, 0);
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(columns, 0, 1);
        page.Controls.Add(layout);
        page.ResumeLayout(true);
    }
}
