#nullable enable
namespace MiniSupermarket.WinForms;

public partial class FormQuickReport : Form
{
    private int _loadVersion;

    public FormQuickReport()
    {
        InitializeComponent();
        ApplyTabStyles(0);
    }

    private async void FormQuickReport_Load(object? sender, EventArgs e)
    {
        await LoadReportAsync();
    }

    private async void btnRunReport_Click(object? sender, EventArgs e)
    {
        await LoadReportAsync();
    }

    private void ApplyTabStyles(int index)
    {
        UiTheme.StyleButton(btnTabDaily, index == 0 ? ButtonVariant.Primary : ButtonVariant.Ghost);
        UiTheme.StyleButton(btnTabCashiers, index == 1 ? ButtonVariant.Primary : ButtonVariant.Ghost);
        UiTheme.StyleButton(btnTabTopAndStock, index == 2 ? ButtonVariant.Primary : ButtonVariant.Ghost);

        panelDaily.Visible = index == 0;
        panelCashiers.Visible = index == 1;
        panelTopAndStock.Visible = index == 2;
    }

    private async Task SwitchTabAsync(int index)
    {
        using (UiTheme.FreezeRedraw(tabContentHost))
        {
            ApplyTabStyles(index);
        }

        if (index == 0) await LoadReportAsync();
        else if (index == 1) await LoadCashierRevenueAsync(useRange: false);
        else await LoadTopAndStockAsync();
    }

    private async Task LoadReportAsync()
    {
        int version = ++_loadVersion;
        btnRunReport.Enabled = false;
        btnRunReport.Text = "Đang tải...";
        try
        {
            var dateParam = dtpReportDate.Value.ToString("yyyy-MM-dd");
            var report = await ApiClientService.ReadAsync<QuickReportDto>($"orders/quick-report?date={dateParam}");
            if (IsDisposed || version != _loadVersion) return;

            lblTotalOrders.Text = $"{report.TotalOrders:N0}";
            cardOrders.SubLabel.Text = $"Hóa đơn lập ngày {report.ReportDate:dd/MM/yyyy}";

            lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
            cardRevenue.SubLabel.Text = report.TotalOrders > 0
                ? $"TB {(report.TotalRevenue / report.TotalOrders):N0} đ / hóa đơn"
                : "Chưa phát sinh doanh thu";

            lblBestSeller.Text = report.BestSellerName;
            cardBestSeller.SubLabel.Text = report.BestSellerQuantity > 0
                ? $"Đã bán {report.BestSellerQuantity:N0} đơn vị trong ngày"
                : "Chưa có sản phẩm bán ra";

            dgvDayOrders.DataSource = report.Orders;
            lblSummaryNote.Text = report.TotalOrders > 0
                ? $"Đã thống kê {report.TotalOrders} hóa đơn ngày {report.ReportDate:dd/MM/yyyy} với tổng doanh thu {report.TotalRevenue:N0} đ."
                : $"Ngày {report.ReportDate:dd/MM/yyyy} chưa có hóa đơn nào. Nhấn \"Ngày mẫu (01/10/2026)\" để xem 15 hóa đơn mẫu hoặc lập đơn ở quầy POS.";
        }
        catch (Exception ex)
        {
            if (!IsDisposed && version == _loadVersion)
            {
                FormMainShell.Report(this, "Không thể tải báo cáo doanh thu: " + ex.Message, FeedbackKind.Error);
            }
        }
        finally
        {
            if (!IsDisposed && version == _loadVersion)
            {
                btnRunReport.Enabled = true;
                btnRunReport.Text = "Xem báo cáo";
            }
        }
    }

    private async Task LoadCashierRevenueAsync(bool useRange)
    {
        btnFilterCashiersRange.Enabled = false;
        btnLoadAllCashiers.Enabled = false;
        try
        {
            string endpoint = useRange
                ? $"reports/revenue-by-date-range?fromDate={dtpFromDate.Value:yyyy-MM-dd}&toDate={dtpToDate.Value:yyyy-MM-dd}"
                : "reports/revenue-by-cashier";

            var result = await ApiClientService.ReadAsync<CashierRevenueReportDto>(endpoint);
            if (IsDisposed) return;

            cardCashierCount.ValueLabel.Text = $"{result.TotalCashiers:N0}";
            cardGrandRevenue.ValueLabel.Text = $"{result.GrandTotalRevenue:N0} đ";

            var leader = result.Data.FirstOrDefault();
            cardTopCashier.ValueLabel.Text = leader is null ? "Chưa có dữ liệu" : leader.CashierUsername;
            cardTopCashier.SubLabel.Text = leader is null
                ? "Không có hóa đơn trong khoảng chọn"
                : $"{leader.TotalRevenue:N0} đ ({leader.TotalOrders} hóa đơn)";

            lblCashiersHeading.Text = useRange
                ? $"DOANH THU THU NGÂN TỪ {dtpFromDate.Value:dd/MM/yyyy} ĐẾN {dtpToDate.Value:dd/MM/yyyy} (sp_GetRevenueByDateRange)"
                : "BẢNG TỔNG HỢP DOANH THU THEO THU NGÂN (sp_GetRevenueByCashier)";

            dgvCashierRevenue.DataSource = result.Data;
        }
        catch (Exception ex)
        {
            FormMainShell.Report(this, "Không thể thực thi báo cáo Stored Procedure: " + ex.Message, FeedbackKind.Error);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnFilterCashiersRange.Enabled = true;
                btnLoadAllCashiers.Enabled = true;
            }
        }
    }

    private async Task LoadTopAndStockAsync()
    {
        btnFilterLowStock.Enabled = false;
        try
        {
            int threshold = (int)nudMinStock.Value;
            var topTask = ApiClientService.ReadAsync<TopSellingReportDto>("reports/top5-selling-products");
            var lowStockTask = ApiClientService.ReadAsync<LowStockReportDto>($"ado-products/filter-stock?minStock={threshold}");
            await Task.WhenAll(topTask, lowStockTask);
            if (IsDisposed) return;

            dgvTopProducts.DataSource = topTask.Result.Data;
            dgvLowStock.DataSource = lowStockTask.Result.Data;
        }
        catch (Exception ex)
        {
            FormMainShell.Report(this, "Không thể tải thống kê Top 5 & Tồn kho thấp: " + ex.Message, FeedbackKind.Error);
        }
        finally
        {
            if (!IsDisposed) btnFilterLowStock.Enabled = true;
        }
    }
}

internal sealed record QuickReportDto(
    DateTime ReportDate,
    int TotalOrders,
    decimal TotalRevenue,
    string BestSellerName,
    int BestSellerQuantity,
    List<OrderRow> Orders);

internal sealed record CashierRevenueRow(
    string CashierUsername,
    int TotalOrders,
    decimal TotalRevenue,
    int TotalPointsAwarded);

internal sealed record CashierRevenueReportDto(
    bool Success,
    string GeneratedAt,
    int TotalCashiers,
    decimal GrandTotalRevenue,
    List<CashierRevenueRow> Data);

internal sealed record TopSellingProductRow(
    int ProductId,
    string Barcode,
    string ProductName,
    int TotalQuantitySold,
    decimal TotalRevenue);

internal sealed record TopSellingReportDto(
    bool Success,
    string GeneratedAt,
    List<TopSellingProductRow> Data);

internal sealed record LowStockReportDto(
    int MinStock,
    int TotalFound,
    List<ProductDto> Data);
