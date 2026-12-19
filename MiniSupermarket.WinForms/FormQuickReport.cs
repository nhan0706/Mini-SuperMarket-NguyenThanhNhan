#nullable enable
namespace MiniSupermarket.WinForms;

public partial class FormQuickReport : Form
{
    private int _loadVersion;

    public FormQuickReport()
    {
        InitializeComponent();
    }

    private async void FormQuickReport_Load(object? sender, EventArgs e)
    {
        await LoadReportAsync();
    }

    private async void btnRunReport_Click(object? sender, EventArgs e)
    {
        await LoadReportAsync();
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
}

internal sealed record QuickReportDto(
    DateTime ReportDate,
    int TotalOrders,
    decimal TotalRevenue,
    string BestSellerName,
    int BestSellerQuantity,
    List<OrderRow> Orders);
