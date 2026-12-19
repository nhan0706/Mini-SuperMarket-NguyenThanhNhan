namespace MiniSupermarket.WinForms;

internal class ManagementListForm<T> : UserControl where T : class
{
    protected readonly DataGridView Grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false,
        AllowUserToAddRows = false, AllowUserToDeleteRows = false, MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = SystemColors.Window,
        AccessibleName = "Danh sách kết quả"
    };

    private readonly FlowLayoutPanel actions = new()
    {
        Dock = DockStyle.Fill, AutoSize = true, WrapContents = true, Padding = new Padding(0, 0, 0, 6)
    };
    private readonly Label status = new() { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(0, 8, 0, 0) };
    private readonly TextBox search = new()
    {
        Width = 210, AccessibleName = "Từ khóa tìm kiếm", Margin = new Padding(3, 8, 8, 3)
    };
    private readonly Func<string, string> getEndpoint;
    private bool busy;

    protected ManagementListForm(string title, Func<string, string> getEndpoint, string? searchLabel = "Từ khóa")
    {
        this.getEndpoint = getEndpoint;
        Text = title;
        AutoScaleMode = AutoScaleMode.Font;
        Font = SystemFonts.MessageBoxFont;
        MinimumSize = new Size(740, 440);
        ClientSize = new Size(1020, 560);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(16) };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(actions, 0, 0);
        layout.Controls.Add(Grid, 0, 1);
        layout.Controls.Add(status, 0, 2);
        Controls.Add(layout);

        if (searchLabel is not null)
        {
            actions.Controls.Add(new Label { Text = searchLabel, AutoSize = true, Margin = new Padding(0, 11, 4, 3) });
            actions.Controls.Add(search);
            AddAction("Tìm", ReloadAsync);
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
            await ReloadAsync();
        });
        Load += async (_, _) => await PerformAsync(ReloadAsync);
    }

    protected void AddColumn(string property, string label, float weight = 100, string? format = null)
    {
        var column = new DataGridViewTextBoxColumn
        {
            DataPropertyName = property, HeaderText = label, FillWeight = weight, MinimumWidth = 55,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (format is not null) column.DefaultCellStyle.Format = format;
        Grid.Columns.Add(column);
    }

    protected Button AddAction(string title, Func<Task> operation)
    {
        var button = new Button { Text = title, AutoSize = true, MinimumSize = new Size(82, 34), Padding = new Padding(6, 0, 6, 0) };
        button.Click += async (_, _) => await PerformAsync(operation);
        actions.Controls.Add(button);
        return button;
    }

    protected T? Selected()
    {
        if (Grid.CurrentRow?.DataBoundItem is T row) return row;
        Form1.Report(this, "Vui lòng chọn một dòng trong danh sách.");
        return null;
    }

    protected async Task ReloadAsync()
    {
        var rows = await ApiClientService.ReadAsync<List<T>>(getEndpoint(Uri.EscapeDataString(search.Text.Trim())));
        if (IsDisposed) return;
        Grid.DataSource = rows;
        status.Text = $"Số bản ghi: {rows.Count}";
    }

    private async Task PerformAsync(Func<Task> operation)
    {
        if (busy) return;
        busy = true;
        actions.Enabled = false;
        UseWaitCursor = true;
        try
        {
            await operation();
        }
        catch (Exception error)
        {
            Form1.Report(this, error.Message);
        }
        finally
        {
            if (!IsDisposed)
            {
                UseWaitCursor = false;
                actions.Enabled = true;
            }
            busy = false;
        }
    }
}
