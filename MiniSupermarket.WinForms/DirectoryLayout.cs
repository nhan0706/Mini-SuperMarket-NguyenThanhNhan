#nullable enable
namespace MiniSupermarket.WinForms;

internal static class DirectoryLayout
{
    internal static void Arrange(Form page, Label title, DataGridView list, Control[] filters, Control[] fields, Button[] commands)
    {
        page.SuspendLayout();
        page.Controls.Clear();
        title.Dispose();
        page.BackColor = UiTheme.CanvasBg;
        page.Font = UiTheme.FontBody();

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(20),
            BackColor = UiTheme.CanvasBg
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Top Filter Toolbar Card
        var toolbarCard = new RoundedCard
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(14, 10, 14, 10),
            Margin = new Padding(0, 0, 0, 16)
        };
        var toolbar = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            WrapContents = true,
            Margin = Padding.Empty
        };
        foreach (var control in filters)
        {
            switch (control)
            {
                case Label lbl:
                    UiTheme.StyleFieldLabel(lbl);
                    lbl.AutoSize = true;
                    lbl.Margin = new Padding(0, 10, 8, 2);
                    break;
                case TextBox search:
                    UiTheme.StyleTextBox(search);
                    search.Width = 240;
                    search.Margin = new Padding(0, 5, 8, 2);
                    break;
                case Button btn:
                    UiTheme.StyleButton(btn, btn.Text.Contains("Tìm", StringComparison.OrdinalIgnoreCase)
                        ? ButtonVariant.Primary
                        : ButtonVariant.Ghost);
                    btn.MinimumSize = new Size(88, 34);
                    btn.Margin = new Padding(0, 2, 8, 2);
                    break;
            }
            toolbar.Controls.Add(control);
        }
        toolbarCard.Controls.Add(toolbar);

        // Two-Column Content: Left Table Card (62%) + Right Editor Card (38%)
        var columns = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty,
            BackColor = UiTheme.CanvasBg
        };
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var listCard = new RoundedCard
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 14, 0)
        };
        list.Dock = DockStyle.Fill;
        list.Margin = Padding.Empty;
        UiTheme.StyleGrid(list);
        listCard.Controls.Add(list);

        var editorCard = new RoundedCard
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            Margin = Padding.Empty
        };
        var editorHeading = new Label
        {
            Text = "THÔNG TIN CHI TIẾT",
            Dock = DockStyle.Top,
            Height = 28,
            Font = UiTheme.FontSemiBold(9.5F),
            ForeColor = UiTheme.PrimaryPressed
        };

        var editorHost = new Panel
        {
            AutoScroll = true,
            Dock = DockStyle.Fill,
            BackColor = UiTheme.Surface
        };
        var editor = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            Padding = new Padding(0, 4, 6, 4),
            BackColor = UiTheme.Surface
        };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        foreach (var control in fields)
        {
            var row = editor.RowCount++;
            editor.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            control.Dock = DockStyle.Fill;

            switch (control)
            {
                case Label lbl:
                    UiTheme.StyleFieldLabel(lbl);
                    lbl.Margin = new Padding(0, 6, 0, 4);
                    break;
                case TextBox tb:
                    UiTheme.StyleTextBox(tb);
                    tb.Margin = new Padding(0, 0, 0, 8);
                    break;
                case ComboBox cb:
                    UiTheme.StyleComboBox(cb);
                    cb.Margin = new Padding(0, 0, 0, 8);
                    break;
                default:
                    control.Margin = new Padding(0, 0, 0, 8);
                    break;
            }
            editor.Controls.Add(control, 0, row);
        }

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            Margin = new Padding(0, 10, 0, 0)
        };
        foreach (var button in commands)
        {
            var variant = ResolveCommandVariant(button.Text);
            UiTheme.StyleButton(button, variant);
            button.AutoSize = true;
            button.MinimumSize = new Size(88, 36);
            button.Margin = new Padding(0, 0, 8, 6);
            buttons.Controls.Add(button);
        }
        var lastRow = editor.RowCount++;
        editor.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        editor.Controls.Add(buttons, 0, lastRow);

        editorHost.Controls.Add(editor);
        editorCard.Controls.Add(editorHost);
        editorCard.Controls.Add(editorHeading);

        columns.Controls.Add(listCard, 0, 0);
        columns.Controls.Add(editorCard, 1, 0);
        layout.Controls.Add(toolbarCard, 0, 0);
        layout.Controls.Add(columns, 0, 1);
        page.Controls.Add(layout);
        page.ResumeLayout(true);
    }

    private static ButtonVariant ResolveCommandVariant(string text)
    {
        if (text.Contains("Xóa", StringComparison.OrdinalIgnoreCase)) return ButtonVariant.SoftDanger;
        if (text.Contains("Thêm", StringComparison.OrdinalIgnoreCase)) return ButtonVariant.Primary;
        return ButtonVariant.Secondary;
    }
}
