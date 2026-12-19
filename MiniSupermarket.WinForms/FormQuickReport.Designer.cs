#nullable enable
namespace MiniSupermarket.WinForms;

partial class FormQuickReport
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(20),
            BackColor = UiTheme.CanvasBg
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 168));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Top Filter Card
        var filterCard = new RoundedCard
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(16, 12, 16, 12),
            Margin = new Padding(0, 0, 0, 16)
        };
        var filterBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            Margin = Padding.Empty
        };

        var lblDate = new Label
        {
            Text = "Chọn ngày báo cáo:",
            AutoSize = true,
            Margin = new Padding(0, 9, 8, 2)
        };
        UiTheme.StyleFieldLabel(lblDate);

        dtpReportDate = new DateTimePicker
        {
            Name = "dtpReportDate",
            Format = DateTimePickerFormat.Short,
            Width = 148,
            Font = UiTheme.FontBody(10F),
            Value = DateTime.Today,
            Margin = new Padding(0, 4, 10, 2)
        };

        btnRunReport = new Button { Name = "btnRunReport", Text = "Xem báo cáo", AutoSize = true, Margin = new Padding(0, 1, 10, 1) };
        UiTheme.StyleButton(btnRunReport, ButtonVariant.Primary);
        btnRunReport.MinimumSize = new Size(124, 34);

        btnToday = new Button { Name = "btnToday", Text = "Hôm nay", AutoSize = true, Margin = new Padding(0, 1, 8, 1) };
        UiTheme.StyleButton(btnToday, ButtonVariant.Ghost);
        btnToday.MinimumSize = new Size(88, 34);

        btnSampleDate = new Button { Name = "btnSampleDate", Text = "Ngày mẫu (01/10/2026)", AutoSize = true, Margin = new Padding(0, 1, 0, 1) };
        UiTheme.StyleButton(btnSampleDate, ButtonVariant.Secondary);
        btnSampleDate.MinimumSize = new Size(166, 34);

        filterBar.Controls.AddRange([lblDate, dtpReportDate, btnRunReport, btnToday, btnSampleDate]);
        filterCard.Controls.Add(filterBar);

        // 3 Elevated KPI Cards
        var kpiGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 16),
            BackColor = UiTheme.CanvasBg
        };
        kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        cardOrders = new KpiStatCard("TỔNG SỐ HÓA ĐƠN", UiIconKind.Receipt, UiTheme.Info, UiTheme.InfoSoft, "Hóa đơn phát sinh trong ngày")
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 10, 0)
        };
        cardRevenue = new KpiStatCard("TỔNG DOANH THU", UiIconKind.RevenueCoin, UiTheme.Primary, UiTheme.PrimarySoft, "Tổng giá trị thanh toán")
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(5, 0, 5, 0)
        };
        cardBestSeller = new KpiStatCard("MẶT HÀNG BÁN CHẠY NHẤT", UiIconKind.Trophy, UiTheme.Amber, UiTheme.AmberSoft, "Tính theo tổng số lượng bán")
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(10, 0, 0, 0)
        };

        lblTotalOrders = cardOrders.ValueLabel;
        lblTotalOrders.Name = "lblTotalOrders";
        lblTotalRevenue = cardRevenue.ValueLabel;
        lblTotalRevenue.Name = "lblTotalRevenue";
        lblBestSeller = cardBestSeller.ValueLabel;
        lblBestSeller.Name = "lblBestSeller";
        lblBestSeller.Font = UiTheme.FontDisplay(13.5F, FontStyle.Bold);

        kpiGrid.Controls.Add(cardOrders, 0, 0);
        kpiGrid.Controls.Add(cardRevenue, 1, 0);
        kpiGrid.Controls.Add(cardBestSeller, 2, 0);

        // Orders Breakdown Table Card
        var tableCard = new RoundedCard
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16)
        };

        var tableLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UiTheme.Surface
        };
        tableLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tableLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var lblTableHeader = new Label
        {
            Text = "CHI TIẾT HÓA ĐƠN TRONG NGÀY",
            AutoSize = true,
            Font = UiTheme.FontSemiBold(9.5F),
            ForeColor = UiTheme.PrimaryPressed,
            Margin = new Padding(0, 0, 0, 4)
        };

        lblSummaryNote = new Label
        {
            Name = "lblSummaryNote",
            AutoSize = true,
            Font = UiTheme.FontBody(9F),
            ForeColor = UiTheme.TextSecondary,
            Margin = new Padding(0, 0, 0, 10),
            Text = "Chọn ngày và nhấn \"Xem báo cáo\" để xem thống kê."
        };

        dgvDayOrders = new DataGridView
        {
            Name = "dgvDayOrders",
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        UiTheme.StyleGrid(dgvDayOrders);
        dgvDayOrders.Columns.AddRange(
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(OrderRow.OrderCode), HeaderText = "Mã hóa đơn", FillWeight = 160 },
            new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(OrderRow.CreatedDate),
                HeaderText = "Thời gian lập",
                FillWeight = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(OrderRow.CashierUsername), HeaderText = "Thu ngân", FillWeight = 95 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(OrderRow.TotalItems), HeaderText = "Số lượng", FillWeight = 70 },
            new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(OrderRow.FinalAmount),
                HeaderText = "Tổng tiền (₫)",
                FillWeight = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(OrderRow.RewardPoints), HeaderText = "Điểm cộng", FillWeight = 75 });

        tableLayout.Controls.Add(lblTableHeader, 0, 0);
        tableLayout.Controls.Add(lblSummaryNote, 0, 1);
        tableLayout.Controls.Add(dgvDayOrders, 0, 2);
        tableCard.Controls.Add(tableLayout);

        root.Controls.Add(filterCard, 0, 0);
        root.Controls.Add(kpiGrid, 0, 1);
        root.Controls.Add(tableCard, 0, 2);
        Controls.Add(root);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = UiTheme.CanvasBg;
        ClientSize = new Size(1020, 620);
        Name = "FormQuickReport";
        Text = "Báo cáo doanh thu nhanh";

        Load += FormQuickReport_Load;
        btnRunReport.Click += btnRunReport_Click;
        btnToday.Click += async (_, _) => { dtpReportDate.Value = DateTime.Today; await LoadReportAsync(); };
        btnSampleDate.Click += async (_, _) => { dtpReportDate.Value = new DateTime(2026, 10, 1); await LoadReportAsync(); };
    }

    private DateTimePicker dtpReportDate = null!;
    private Button btnRunReport = null!;
    private Button btnToday = null!;
    private Button btnSampleDate = null!;
    private KpiStatCard cardOrders = null!;
    private KpiStatCard cardRevenue = null!;
    private KpiStatCard cardBestSeller = null!;
    private Label lblTotalOrders = null!;
    private Label lblTotalRevenue = null!;
    private Label lblBestSeller = null!;
    private Label lblSummaryNote = null!;
    private DataGridView dgvDayOrders = null!;
}
