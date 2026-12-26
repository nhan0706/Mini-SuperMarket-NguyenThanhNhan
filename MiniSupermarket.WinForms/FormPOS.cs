#nullable enable
using System.Net;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public partial class FormPOS : Form
{
    private readonly List<CartItemDto> _cart = new();
    private List<ProductDto> _products = new();
    private List<CustomerDto> _customers = new();
    private int? _selectedCustomerId;

    public FormPOS()
    {
        InitializeComponent();
        SetupCartGrid();
    }

    private void SetupCartGrid()
    {
        dgvCart.AutoGenerateColumns = false;
        dgvCart.Columns.Clear();
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CartItemDto.ProductId),
            HeaderText = "Mã SP",
            Width = 84
        });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CartItemDto.ProductName),
            HeaderText = "Tên Sản Phẩm",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CartItemDto.UnitPrice),
            HeaderText = "Đơn giá",
            Width = 118,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CartItemDto.Quantity),
            HeaderText = "SL",
            Width = 60,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CartItemDto.TotalPrice),
            HeaderText = "Thành tiền",
            Width = 132,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
        });
    }

    private async void FormPOS_Load(object? sender, EventArgs e)
    {
        await LoadLookupsAsync();
        txtBarcode.Focus();
    }

    private async Task LoadLookupsAsync()
    {
        try
        {
            _products = await ApiClientService.ReadAsync<List<ProductDto>>("products");
            _customers = await ApiClientService.ReadAsync<List<CustomerDto>>("customers");
            if (IsDisposed) return;

            cboQuickProduct.DataSource = _products.Where(p => p.StockQuantity > 0).ToList();
            cboQuickProduct.DisplayMember = nameof(ProductDto.DisplayText);
            cboQuickProduct.ValueMember = nameof(ProductDto.ProductId);

            cboCustomer.DataSource = _customers;
            cboCustomer.DisplayMember = nameof(CustomerDto.CustomerName);
            cboCustomer.ValueMember = nameof(CustomerDto.CustomerId);
            if (_customers.Count > 0)
            {
                SelectCustomer(_customers[0]);
            }
        }
        catch (Exception ex)
        {
            FormMainShell.Report(this, "Không thể tải dữ liệu quầy POS: " + ex.Message, FeedbackKind.Error);
        }
    }

    private void SelectCustomer(CustomerDto customer)
    {
        _selectedCustomerId = customer.CustomerId;
        lblCustomerName.Text = $"{customer.CustomerName}  ·  Hạng {customer.MembershipRank} ({customer.RewardPoints:N0} điểm)";
        if (cboCustomer.SelectedValue is not int current || current != customer.CustomerId)
        {
            cboCustomer.SelectedValue = customer.CustomerId;
        }
    }

    private void cboCustomer_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cboCustomer.SelectedItem is CustomerDto selected)
        {
            _selectedCustomerId = selected.CustomerId;
            lblCustomerName.Text = $"{selected.CustomerName}  ·  Hạng {selected.MembershipRank} ({selected.RewardPoints:N0} điểm)";
        }
    }

    private void ApplyQuickCash(decimal amount)
    {
        decimal value = amount < 0 ? _cart.Sum(x => x.TotalPrice) : amount;
        txtCashReceived.Text = value.ToString("0");
    }

    // Bắt sự kiện quét mã Barcode (nhấn Enter)
    private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
        {
            e.SuppressKeyPress = true;
            string barcode = txtBarcode.Text.Trim();
            txtBarcode.Clear();
            await AddProductToCartByBarcodeAsync(barcode);
        }
    }

    private async void btnQuickAdd_Click(object? sender, EventArgs e)
    {
        if (cboQuickProduct.SelectedItem is ProductDto selected)
        {
            await AddProductToCartByBarcodeAsync(selected.Barcode);
        }
    }

    private async Task AddProductToCartByBarcodeAsync(string barcode)
    {
        try
        {
            // Gọi API ADO.NET thuần (Connected Mode - MySqlDataReader) tra cứu mã vạch siêu tốc
            using var response = await ApiClientService.Client.GetAsync($"ado-products/barcode/{Uri.EscapeDataString(barcode)}");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                FormMainShell.Report(this, $"Không tìm thấy sản phẩm có mã vạch \"{barcode}\"!", FeedbackKind.Warning);
                return;
            }
            if (!response.IsSuccessStatusCode)
            {
                var error = await ApiClientService.ReadErrorAsync(response, "Không thể tra cứu sản phẩm.");
                FormMainShell.Report(this, error, FeedbackKind.Error);
                return;
            }

            var product = await response.Content.ReadFromJsonAsync<ProductDto>();
            if (product is null) return;

            var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
            var nextQuantity = (existingItem?.Quantity ?? 0) + 1;
            if (nextQuantity > Math.Min(product.StockQuantity, 10000))
            {
                FormMainShell.Report(this,
                    $"Sản phẩm \"{product.ProductName}\" chỉ còn {product.StockQuantity} trong kho!",
                    FeedbackKind.Warning);
                return;
            }

            if (existingItem != null)
            {
                existingItem.Quantity = nextQuantity;
            }
            else
            {
                _cart.Add(new CartItemDto
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    UnitPrice = product.Price,
                    Quantity = 1,
                    MaxStock = product.StockQuantity
                });
            }
            UpdateCartDisplay();
        }
        catch (Exception ex)
        {
            FormMainShell.Report(this, "Lỗi kết nối máy chủ: " + ex.Message, FeedbackKind.Error);
        }
    }

    private void btnIncreaseQty_Click(object? sender, EventArgs e)
    {
        if (dgvCart.CurrentRow?.DataBoundItem is not CartItemDto item) return;
        if (item.Quantity + 1 > Math.Min(item.MaxStock, 10000))
        {
            FormMainShell.Report(this, $"Sản phẩm \"{item.ProductName}\" chỉ còn {item.MaxStock} trong kho!", FeedbackKind.Warning);
            return;
        }
        item.Quantity++;
        UpdateCartDisplay();
    }

    private void btnDecreaseQty_Click(object? sender, EventArgs e)
    {
        if (dgvCart.CurrentRow?.DataBoundItem is not CartItemDto item) return;
        if (item.Quantity <= 1) _cart.Remove(item);
        else item.Quantity--;
        UpdateCartDisplay();
    }

    private async void txtCustomerPhone_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtCustomerPhone.Text))
        {
            e.SuppressKeyPress = true;
            await LookupCustomerByPhoneAsync();
        }
    }

    private async void btnFindCustomer_Click(object? sender, EventArgs e)
    {
        await LookupCustomerByPhoneAsync();
    }

    private async Task LookupCustomerByPhoneAsync()
    {
        var phone = txtCustomerPhone.Text.Trim();
        if (string.IsNullOrWhiteSpace(phone)) return;

        try
        {
            using var response = await ApiClientService.Client.GetAsync($"customers/phone/{Uri.EscapeDataString(phone)}");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                FormMainShell.Report(this, "Không tìm thấy khách hàng theo số điện thoại vừa nhập.", FeedbackKind.Warning);
                return;
            }
            if (!response.IsSuccessStatusCode)
            {
                FormMainShell.Report(this, await ApiClientService.ReadErrorAsync(response, "Không thể tra cứu khách hàng."), FeedbackKind.Error);
                return;
            }

            var customer = await response.Content.ReadFromJsonAsync<CustomerDto>();
            if (customer is not null)
            {
                SelectCustomer(customer);
                FormMainShell.Report(this, $"Đã chọn khách hàng: {customer.CustomerName} (Hạng {customer.MembershipRank}).", FeedbackKind.Success);
            }
        }
        catch (Exception ex)
        {
            FormMainShell.Report(this, "Lỗi tra cứu khách hàng: " + ex.Message, FeedbackKind.Error);
        }
    }

    private void btnRemoveLine_Click(object? sender, EventArgs e)
    {
        if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item)
        {
            _cart.Remove(item);
            UpdateCartDisplay();
        }
    }

    private async void btnOrderHistory_Click(object? sender, EventArgs e)
    {
        using var orders = new FormOrders();
        await FormMainShell.OpenInlineAsync(this, orders);
        await LoadLookupsAsync();
    }

    private void UpdateCartDisplay()
    {
        dgvCart.DataSource = null;
        dgvCart.DataSource = _cart;
        decimal total = _cart.Sum(x => x.TotalPrice);
        lblTotalAmount.Text = $"{total:N0} đ";
        CalculateChange();
    }

    private void txtCashReceived_TextChanged(object? sender, EventArgs e)
    {
        CalculateChange();
    }

    private void CalculateChange()
    {
        decimal total = _cart.Sum(x => x.TotalPrice);
        if (decimal.TryParse(txtCashReceived.Text.Trim(), out decimal cashReceived))
        {
            decimal change = cashReceived - total;
            lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
            lblChange.ForeColor = change >= 0 ? UiTheme.PrimaryPressed : UiTheme.Danger;
        }
        else
        {
            lblChange.Text = "0 đ";
            lblChange.ForeColor = UiTheme.TextPrimary;
        }
    }

    private void FormPOS_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F9)
        {
            e.SuppressKeyPress = true;
            btnCheckout_Click(sender, e);
        }
    }

    private async void btnCheckout_Click(object? sender, EventArgs e)
    {
        if (_cart.Count == 0)
        {
            FormMainShell.Report(this, "Giỏ hàng đang trống! Hãy quét mã vạch hoặc chọn sản phẩm.", FeedbackKind.Warning);
            return;
        }

        if (_selectedCustomerId is not int customerId || customerId <= 0)
        {
            FormMainShell.Report(this, "Vui lòng chọn hoặc tìm khách hàng trước khi thanh toán!", FeedbackKind.Warning);
            return;
        }

        decimal total = _cart.Sum(x => x.TotalPrice);
        if (decimal.TryParse(txtCashReceived.Text.Trim(), out decimal cashReceived) && cashReceived < total)
        {
            FormMainShell.Report(this, "Số tiền khách đưa chưa đủ để thanh toán hóa đơn!", FeedbackKind.Warning);
            return;
        }

        btnCheckout.Enabled = false;
        btnCheckout.Text = "Đang xử lý thanh toán...";
        try
        {
            // Gọi API ADO.NET Transaction ACID (POST /api/checkout)
            var orderRequest = new
            {
                CashierUsername = SessionManager.CurrentUsername,
                CustomerId = customerId,
                Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
            };

            var response = await ApiClientService.Client.PostAsJsonAsync("checkout", orderRequest);
            if (response.IsSuccessStatusCode)
            {
                var createdOrder = await response.Content.ReadFromJsonAsync<PosCheckoutResultDto>();
                FormMainShell.Report(this,
                    createdOrder is null
                        ? "Thanh toán thành công và đã lưu hóa đơn!"
                        : $"Thanh toán thành công · Mã {createdOrder.OrderCode} · Tổng {createdOrder.FinalAmount:N0} đ · Cộng +{createdOrder.RewardPointsAdded} điểm.",
                    FeedbackKind.Success);

                _cart.Clear();
                UpdateCartDisplay();
                txtCashReceived.Clear();
                txtCustomerPhone.Clear();
                await LoadLookupsAsync();
                txtBarcode.Focus();
            }
            else
            {
                var error = await ApiClientService.ReadErrorAsync(response, "Thanh toán thất bại từ máy chủ!");
                FormMainShell.Report(this, error, FeedbackKind.Error);
            }
        }
        catch (Exception ex)
        {
            FormMainShell.Report(this, "Lỗi kết nối máy chủ: " + ex.Message, FeedbackKind.Error);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnCheckout.Enabled = true;
                btnCheckout.Text = "THANH TOÁN (F9)";
            }
        }
    }

    private async void btnClearCart_Click(object? sender, EventArgs e)
    {
        if (_cart.Count == 0) return;
        if (!await FormMainShell.ConfirmAsync(this, "Bạn có chắc muốn hủy toàn bộ giỏ hàng hiện tại?")) return;

        _cart.Clear();
        UpdateCartDisplay();
        txtCashReceived.Clear();
        txtBarcode.Focus();
    }
}

public sealed class PosCheckoutResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public int TotalItems { get; set; }
    public decimal FinalAmount { get; set; }
    public int RewardPointsAdded { get; set; }
}

public class CartItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int MaxStock { get; set; } = 10000;
    public decimal TotalPrice => UnitPrice * Quantity;
}

public class ProductDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string DisplayText => $"{ProductName} ({Barcode}) · Tồn: {StockQuantity}";
}
