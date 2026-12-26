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
        var shell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(20),
            BackColor = UiTheme.CanvasBg
        };
        shell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Top Segmented Tab Switcher Card
        var tabCard = new RoundedCard
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(12, 8, 12, 8),
            Margin = new Padding(0, 0, 0, 14)
        };
        var tabBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            Margin = Padding.Empty
        };

        btnTabDaily = new Button { Name = "btnTabDaily", Text = "Tổng quan ngày", AutoSize = true, Margin = new Padding(0, 0, 8, 0) };
        btnTabCashiers = new Button { Name = "btnTabCashiers", Text = "Doanh thu thu ngân (SP)", AutoSize = true, Margin = new Padding(0, 0, 8, 0) };
        btnTabTopAndStock = new Button { Name = "btnTabTopAndStock", Text = "Top 5 bán chạy & Tồn thấp", AutoSize = true, Margin = Padding.Empty };
        btnTabTopAndStock.UseMnemonic = false;

        tabBar.Controls.AddRange([btnTabDaily, btnTabCashiers, btnTabTopAndStock]);
        tabCard.Controls.Add(tabBar);

        // Content Host for 3 Inline Report Panels
        tabContentHost = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.CanvasBg,
            Margin = Padding.Empty
        };

        panelDaily = BuildDailyPanel();
        panelCashiers = BuildCashiersPanel();
        panelTopAndStock = BuildTopAndStockPanel();

        tabContentHost.Controls.Add(panelTopAndStock);
        tabContentHost.Controls.Add(panelCashiers);
        tabContentHost.Controls.Add(panelDaily);

        shell.Controls.Add(tabCard, 0, 0);
        shell.Controls.Add(tabContentHost, 0, 1);
        Controls.Add(shell);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = UiTheme.CanvasBg;
        ClientSize = new Size(1060, 650);
        Name = "FormQuickReport";
        Text = "Báo cáo doanh thu nhanh";

        Load += FormQuickReport_Load;
        btnTabDaily.Click += async (_, _) => await SwitchTabAsync(0);
        btnTabCashiers.Click += async (_, _) => await SwitchTabAsync(1);
        btnTabTopAndStock.Click += async (_, _) => await SwitchTabAsync(2);
    }

    private TableLayoutPanel BuildDailyPanel()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UiTheme.CanvasBg
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 162));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var filterCard = new RoundedCard
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(16, 10, 16, 10),
            Margin = new Padding(0, 0, 0, 14)
        };
        var filterBar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true, Margin = Padding.Empty };

        var lblDate = new Label { Text = "Chọn ngày báo cáo:", AutoSize = true, Margin = new Padding(0, 9, 8, 2) };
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

        var kpiGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 14),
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

        var tableCard = new RoundedCard { Dock = DockStyle.Fill, Padding = new Padding(16) };
        var tableLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = UiTheme.Surface };
        tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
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

        btnRunReport.Click += btnRunReport_Click;
        btnToday.Click += async (_, _) => { dtpReportDate.Value = DateTime.Today; await LoadReportAsync(); };
        btnSampleDate.Click += async (_, _) => { dtpReportDate.Value = new DateTime(2026, 10, 1); await LoadReportAsync(); };

        return root;
    }

    private TableLayoutPanel BuildCashiersPanel()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UiTheme.CanvasBg,
            Visible = false
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 162));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var filterCard = new RoundedCard
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(16, 10, 16, 10),
            Margin = new Padding(0, 0, 0, 14)
        };
        var bar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true, Margin = Padding.Empty };

        var lblFrom = new Label { Text = "Từ ngày:", AutoSize = true, Margin = new Padding(0, 9, 6, 2) };
        UiTheme.StyleFieldLabel(lblFrom);
        dtpFromDate = new DateTimePicker { Name = "dtpFromDate", Format = DateTimePickerFormat.Short, Width = 135, Font = UiTheme.FontBody(10F), Value = new DateTime(2026, 10, 1), Margin = new Padding(0, 4, 12, 2) };

        var lblTo = new Label { Text = "Đến ngày:", AutoSize = true, Margin = new Padding(0, 9, 6, 2) };
        UiTheme.StyleFieldLabel(lblTo);
        dtpToDate = new DateTimePicker { Name = "dtpToDate", Format = DateTimePickerFormat.Short, Width = 135, Font = UiTheme.FontBody(10F), Value = DateTime.Today, Margin = new Padding(0, 4, 12, 2) };

        btnFilterCashiersRange = new Button { Name = "btnFilterCashiersRange", Text = "Lọc theo khoảng ngày (SP)", AutoSize = true, Margin = new Padding(0, 1, 8, 1) };
        UiTheme.StyleButton(btnFilterCashiersRange, ButtonVariant.Primary);
        btnFilterCashiersRange.MinimumSize = new Size(185, 34);

        btnLoadAllCashiers = new Button { Name = "btnLoadAllCashiers", Text = "Toàn bộ thời gian (SP)", AutoSize = true, Margin = new Padding(0, 1, 0, 1) };
        UiTheme.StyleButton(btnLoadAllCashiers, ButtonVariant.Secondary);
        btnLoadAllCashiers.MinimumSize = new Size(162, 34);

        bar.Controls.AddRange([lblFrom, dtpFromDate, lblTo, dtpToDate, btnFilterCashiersRange, btnLoadAllCashiers]);
        filterCard.Controls.Add(bar);

        var kpiGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = new Padding(0, 0, 0, 14), BackColor = UiTheme.CanvasBg };
        kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        cardCashierCount = new KpiStatCard("SỐ THU NGÂN CÓ ĐƠN", UiIconKind.Customers, UiTheme.Info, UiTheme.InfoSoft, "Stored Procedure: sp_GetRevenueByCashier")
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 10, 0)
        };
        cardGrandRevenue = new KpiStatCard("TỔNG DOANH THU TOÀN CA", UiIconKind.RevenueCoin, UiTheme.Primary, UiTheme.PrimarySoft, "Tổng doanh thu gom theo thu ngân")
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(5, 0, 5, 0)
        };
        cardTopCashier = new KpiStatCard("THU NGÂN DẪN ĐẦU", UiIconKind.Trophy, UiTheme.Amber, UiTheme.AmberSoft, "Doanh thu cao nhất trong kỳ")
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(10, 0, 0, 0)
        };

        kpiGrid.Controls.Add(cardCashierCount, 0, 0);
        kpiGrid.Controls.Add(cardGrandRevenue, 1, 0);
        kpiGrid.Controls.Add(cardTopCashier, 2, 0);

        var tableCard = new RoundedCard { Dock = DockStyle.Fill, Padding = new Padding(16) };
        var tableLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = UiTheme.Surface };
        tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblCashiersHeading = new Label
        {
            Text = "BẢNG TỔNG HỢP DOANH THU THEO THU NGÂN (sp_GetRevenueByCashier)",
            AutoSize = true,
            UseMnemonic = false,
            Font = UiTheme.FontSemiBold(9.5F),
            ForeColor = UiTheme.PrimaryPressed,
            Margin = new Padding(0, 0, 0, 10)
        };

        dgvCashierRevenue = new DataGridView
        {
            Name = "dgvCashierRevenue",
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        UiTheme.StyleGrid(dgvCashierRevenue);
        dgvCashierRevenue.Columns.AddRange(
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(CashierRevenueRow.CashierUsername), HeaderText = "Tài khoản thu ngân", FillWeight = 140 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(CashierRevenueRow.TotalOrders), HeaderText = "Tổng hóa đơn", FillWeight = 90 },
            new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(CashierRevenueRow.TotalRevenue),
                HeaderText = "Tổng doanh thu (₫)",
                FillWeight = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(CashierRevenueRow.TotalPointsAwarded), HeaderText = "Điểm thưởng đã phát", FillWeight = 110 });

        tableLayout.Controls.Add(lblCashiersHeading, 0, 0);
        tableLayout.Controls.Add(dgvCashierRevenue, 0, 1);
        tableCard.Controls.Add(tableLayout);

        root.Controls.Add(filterCard, 0, 0);
        root.Controls.Add(kpiGrid, 0, 1);
        root.Controls.Add(tableCard, 0, 2);

        btnLoadAllCashiers.Click += async (_, _) => await LoadCashierRevenueAsync(useRange: false);
        btnFilterCashiersRange.Click += async (_, _) => await LoadCashierRevenueAsync(useRange: true);

        return root;
    }

    private TableLayoutPanel BuildTopAndStockPanel()
    {
        var split = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTheme.CanvasBg,
            Visible = false
        };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Left: Top 5 Selling Products (sp_GetTop5SellingProducts)
        var topCard = new RoundedCard { Dock = DockStyle.Fill, Padding = new Padding(16), Margin = new Padding(0, 0, 10, 0) };
        var topLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = UiTheme.Surface };
        topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        topLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        topLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var lblTop = new Label
        {
            Text = "TOP 5 SẢN PHẨM BÁN CHẠY NHẤT (sp_GetTop5SellingProducts)",
            AutoSize = true,
            Font = UiTheme.FontSemiBold(9.5F),
            ForeColor = UiTheme.PrimaryPressed,
            Margin = new Padding(0, 0, 0, 12)
        };
        dgvTopProducts = new DataGridView
        {
            Name = "dgvTopProducts",
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        UiTheme.StyleGrid(dgvTopProducts);
        dgvTopProducts.Columns.AddRange(
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(TopSellingProductRow.ProductName), HeaderText = "Sản phẩm", FillWeight = 155, MinimumWidth = 140 },
            new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(TopSellingProductRow.TotalQuantitySold),
                HeaderText = "Đã bán",
                FillWeight = 60,
                MinimumWidth = 60,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            },
            new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(TopSellingProductRow.TotalRevenue),
                HeaderText = "Doanh thu (₫)",
                FillWeight = 115,
                MinimumWidth = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight, Padding = new Padding(6, 4, 14, 4) }
            });
        topLayout.Controls.Add(lblTop, 0, 0);
        topLayout.Controls.Add(dgvTopProducts, 0, 1);
        topCard.Controls.Add(topLayout);

        // Right: Low Stock Alert (ADO.NET MySqlDataReader GET /api/ado-products/filter-stock)
        var stockCard = new RoundedCard { Dock = DockStyle.Fill, Padding = new Padding(16), Margin = new Padding(10, 0, 0, 0) };
        var stockLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = UiTheme.Surface };
        stockLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        stockLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        stockLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        stockLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var lblStock = new Label
        {
            Text = "CẢNH BÁO TỒN KHO THẤP (ADO.NET MySqlDataReader)",
            AutoSize = true,
            Font = UiTheme.FontSemiBold(9.5F),
            ForeColor = UiTheme.Amber,
            Margin = new Padding(0, 0, 0, 8)
        };

        var stockBar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true, Margin = new Padding(0, 0, 0, 10) };
        var lblThreshold = new Label { Text = "Tồn kho <=", AutoSize = true, Margin = new Padding(0, 8, 6, 2) };
        UiTheme.StyleFieldLabel(lblThreshold);
        nudMinStock = new NumericUpDown { Name = "nudMinStock", Minimum = 0, Maximum = 10000, Value = 40, Width = 84, Margin = new Padding(0, 4, 8, 2) };
        UiTheme.StyleNumeric(nudMinStock);
        btnFilterLowStock = new Button { Name = "btnFilterLowStock", Text = "Lọc tồn thấp", AutoSize = true, Margin = Padding.Empty };
        UiTheme.StyleButton(btnFilterLowStock, ButtonVariant.Secondary);
        btnFilterLowStock.MinimumSize = new Size(108, 32);
        stockBar.Controls.AddRange([lblThreshold, nudMinStock, btnFilterLowStock]);

        dgvLowStock = new DataGridView
        {
            Name = "dgvLowStock",
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        UiTheme.StyleGrid(dgvLowStock);
        dgvLowStock.Columns.AddRange(
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.Barcode), HeaderText = "Mã vạch", FillWeight = 115 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.ProductName), HeaderText = "Sản phẩm", FillWeight = 175 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.StockQuantity), HeaderText = "Còn lại", FillWeight = 65 });

        stockLayout.Controls.Add(lblStock, 0, 0);
        stockLayout.Controls.Add(stockBar, 0, 1);
        stockLayout.Controls.Add(dgvLowStock, 0, 2);
        stockCard.Controls.Add(stockLayout);

        split.Controls.Add(topCard, 0, 0);
        split.Controls.Add(stockCard, 1, 0);

        btnFilterLowStock.Click += async (_, _) => await LoadTopAndStockAsync();

        return split;
    }

    private Button btnTabDaily = null!;
    private Button btnTabCashiers = null!;
    private Button btnTabTopAndStock = null!;
    private Panel tabContentHost = null!;
    private TableLayoutPanel panelDaily = null!;
    private TableLayoutPanel panelCashiers = null!;
    private TableLayoutPanel panelTopAndStock = null!;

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

    private DateTimePicker dtpFromDate = null!;
    private DateTimePicker dtpToDate = null!;
    private Button btnFilterCashiersRange = null!;
    private Button btnLoadAllCashiers = null!;
    private KpiStatCard cardCashierCount = null!;
    private KpiStatCard cardGrandRevenue = null!;
    private KpiStatCard cardTopCashier = null!;
    private Label lblCashiersHeading = null!;
    private DataGridView dgvCashierRevenue = null!;

    private DataGridView dgvTopProducts = null!;
    private NumericUpDown nudMinStock = null!;
    private Button btnFilterLowStock = null!;
    private DataGridView dgvLowStock = null!;
}
