#nullable enable
namespace MiniSupermarket.WinForms;

internal class ManagementListForm<T> : Form where T : class
{
    protected readonly DataGridView Grid = new()
    {
        Dock = DockStyle.Fill,
        AutoGenerateColumns = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        AccessibleName = "Danh sách kết quả"
    };

    protected readonly FlowLayoutPanel Actions = new()
    {
        Dock = DockStyle.Fill,
        AutoSize = true,
        WrapContents = true,
        Margin = Padding.Empty
    };

    private readonly Label status = new()
    {
        Dock = DockStyle.Fill,
        AutoSize = true,
        Font = UiTheme.FontBody(9F),
        ForeColor = UiTheme.TextSecondary,
        Padding = new Padding(4, 10, 0, 0)
    };

    private readonly TextBox search = new()
    {
        Width = 220,
        AccessibleName = "Từ khóa tìm kiếm",
        Margin = new Padding(0, 5, 8, 2)
    };

    private readonly Func<string, string> getEndpoint;
    private bool busy;

    protected ManagementListForm(string title, Func<string, string> getEndpoint, string? searchLabel = "Từ khóa")
    {
        this.getEndpoint = getEndpoint;
        Text = title;
        AutoScaleMode = AutoScaleMode.Font;
        Font = UiTheme.FontBody();
        BackColor = UiTheme.CanvasBg;
        MinimumSize = new Size(740, 440);
        ClientSize = new Size(1020, 560);

        UiTheme.StyleGrid(Grid);
        UiTheme.StyleTextBox(search);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(20),
            BackColor = UiTheme.CanvasBg
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var toolbarCard = new RoundedCard
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(14, 10, 14, 10),
            Margin = new Padding(0, 0, 0, 14)
        };
        toolbarCard.Controls.Add(Actions);

        var tableCard = new RoundedCard
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            Margin = Padding.Empty
        };
        tableCard.Controls.Add(Grid);

        layout.Controls.Add(toolbarCard, 0, 0);
        layout.Controls.Add(tableCard, 0, 1);
        layout.Controls.Add(status, 0, 2);
        Controls.Add(layout);

        if (searchLabel is not null)
        {
            var lblSearch = new Label
            {
                Text = searchLabel,
                AutoSize = true,
                Margin = new Padding(0, 10, 6, 2)
            };
            UiTheme.StyleFieldLabel(lblSearch);
            Actions.Controls.Add(lblSearch);
            Actions.Controls.Add(search);
            AddAction("Tìm", ReloadAsync, ButtonVariant.Primary);
            search.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await PerformAsync(ReloadAsync);
                }
            };
        }

        AddAction("Tải lại", async () =>
        {
            search.Clear();
            OnResetFilters();
            await ReloadAsync();
        }, ButtonVariant.Ghost);

        Load += async (_, _) => await PerformAsync(ReloadAsync);
    }

    protected virtual void OnResetFilters() { }

    protected void AddFilterControl(Control control)
    {
        if (control is Label lbl) UiTheme.StyleFieldLabel(lbl);
        else if (control is ComboBox cb) UiTheme.StyleComboBox(cb);
        else if (control is TextBox tb) UiTheme.StyleTextBox(tb);
        Actions.Controls.Add(control);
    }

    protected void AddColumn(string property, string label, float weight = 100, string? format = null)
    {
        var column = new DataGridViewTextBoxColumn
        {
            DataPropertyName = property,
            HeaderText = label,
            FillWeight = weight,
            MinimumWidth = 55,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (format is not null) column.DefaultCellStyle.Format = format;
        Grid.Columns.Add(column);
    }

    protected Button AddAction(string title, Func<Task> operation, ButtonVariant? explicitVariant = null)
    {
        var button = new Button
        {
            Text = title,
            AutoSize = true,
            Margin = new Padding(0, 2, 8, 2)
        };
        var variant = explicitVariant ?? InferVariant(title);
        UiTheme.StyleButton(button, variant);
        button.MinimumSize = new Size(84, 34);
        button.Click += async (_, _) => await PerformAsync(operation);
        Actions.Controls.Add(button);
        return button;
    }

    private static ButtonVariant InferVariant(string title)
    {
        if (title.Contains("Xóa", StringComparison.OrdinalIgnoreCase) ||
            title.Contains("Hủy", StringComparison.OrdinalIgnoreCase))
            return ButtonVariant.SoftDanger;
        if (title.Contains("Thêm", StringComparison.OrdinalIgnoreCase) ||
            title.Contains("Lập", StringComparison.OrdinalIgnoreCase))
            return ButtonVariant.Primary;
        return ButtonVariant.Secondary;
    }

    protected T? Selected()
    {
        if (Grid.CurrentRow?.DataBoundItem is T row) return row;
        FormMainShell.Report(this, "Vui lòng chọn một dòng trong danh sách.", FeedbackKind.Warning);
        return null;
    }

    protected virtual string BuildEndpoint(string encodedKeyword) => getEndpoint(encodedKeyword);

    protected async Task ReloadAsync()
    {
        var rows = await ApiClientService.ReadAsync<List<T>>(BuildEndpoint(Uri.EscapeDataString(search.Text.Trim())));
        if (IsDisposed) return;
        Grid.DataSource = rows;
        status.Text = $"Tổng số bản ghi hiển thị: {rows.Count}";
    }

    protected async Task PerformAsync(Func<Task> operation)
    {
        if (busy) return;
        busy = true;
        Actions.Enabled = false;
        UseWaitCursor = true;
        try
        {
            await operation();
        }
        catch (Exception error)
        {
            FormMainShell.Report(this, error.Message, FeedbackKind.Error);
        }
        finally
        {
            if (!IsDisposed)
            {
                UseWaitCursor = false;
                Actions.Enabled = true;
            }
            busy = false;
        }
    }
}
