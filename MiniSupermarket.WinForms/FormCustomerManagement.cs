using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        public FormCustomerManagement()
        {
            InitializeComponent();
            DirectoryLayout.Arrange(this, lblTitle, dgvCustomers, [lblKeyword, txtKeyword, btnSearch, btnLoad],
                [lblCustomerId, txtCustomerId, lblCustomerName, txtCustomerName, lblPhoneNumber, txtPhoneNumber,
                    lblAddress, txtAddress, lblRewardPoints, txtRewardPoints, lblMembershipRank, cboMembershipRank],
                [btnAdd, btnUpdate, btnDelete]);
            txtCustomerName.MaxLength = 100;
            txtPhoneNumber.MaxLength = 10;
            txtAddress.MaxLength = 200;
        }

        // Cấu hình HttpClient có gắn kèm Bearer Token từ SessionManager
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7123/api/")
            };

            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        // Tự động tải danh sách khách hàng và phân quyền giao diện khi mở Form
        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            var canManage = SessionManager.CurrentRole == "Admin";
            btnAdd.Enabled = canManage;
            btnUpdate.Enabled = canManage;
            btnDelete.Enabled = canManage;

            // Hiển thị thông tin vai trò đang đăng nhập trên tiêu đề Form
            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

            if (cboMembershipRank.Items.Count > 0 && cboMembershipRank.SelectedIndex < 0)
            {
                cboMembershipRank.SelectedIndex = 0;
            }

            await LoadCustomersAsync();
        }

        // Hàm dùng chung: Gọi API GET lấy danh sách khách hàng đổ lên DataGridView
        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = customers;
            }
            catch (Exception ex)
            {
                Form1.Report(this, "Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message);
            }
        }

        // Nút Tải lại danh sách
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // Khi click vào một dòng trên DataGridView: Hiển thị dữ liệu lên các ô nhập liệu
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString() ?? string.Empty;
                txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? string.Empty;
                txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? string.Empty;
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? string.Empty;
                txtRewardPoints.Text = row.Cells["RewardPoints"].Value?.ToString() ?? "0";
                cboMembershipRank.Text = row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
            }
        }

        // Nút THÊM MỚI (CREATE)
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using var client = GetAuthenticatedClient();
                int.TryParse(txtRewardPoints.Text, out int points);

                var newCustomer = new
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = points,
                    MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
                };

                var response = await client.PostAsJsonAsync("customers", newCustomer);
                if (response.IsSuccessStatusCode)
                {
                    Form1.Report(this, "Thêm khách hàng mới thành công!");
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    var message = await ApiClientService.ReadErrorAsync(response, "Thêm mới thất bại!");
                    Form1.Report(this, message);
                }
            }
            catch (Exception ex)
            {
                Form1.Report(this, "Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message);
            }
        }

        // Nút CẬP NHẬT (UPDATE)
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                Form1.Report(this, "Vui lòng chọn khách hàng cần sửa!");
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                int id = int.Parse(txtCustomerId.Text);
                int.TryParse(txtRewardPoints.Text, out int points);

                var updateCustomer = new
                {
                    CustomerId = id,
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = points,
                    MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
                };

                var response = await client.PutAsJsonAsync($"customers/{id}", updateCustomer);
                if (response.IsSuccessStatusCode)
                {
                    Form1.Report(this, "Cập nhật khách hàng thành công!");
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    var message = await ApiClientService.ReadErrorAsync(response, "Cập nhật thất bại!");
                    Form1.Report(this, message);
                }
            }
            catch (Exception ex)
            {
                Form1.Report(this, "Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message);
            }
        }

        // Nút XÓA (DELETE)
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                Form1.Report(this, "Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            if (await Form1.ConfirmAsync(this, $"Bạn có chắc muốn xóa khách hàng ID = {id}?"))
            {
                try
                {
                    using var client = GetAuthenticatedClient();
                    var response = await client.DeleteAsync($"customers/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        Form1.Report(this, "Xóa khách hàng thành công!");
                        await LoadCustomersAsync();
                        ClearInputs();
                    }
                    else
                    {
                        var message = await ApiClientService.ReadErrorAsync(response, "Xóa thất bại!");
                        Form1.Report(this, message);
                    }
                }
                catch (Exception ex)
                {
                    Form1.Report(this, "Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message);
                }
            }
        }

        // Nút TÌM KIẾM (SEARCH theo Tên hoặc Số điện thoại)
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var result = await client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCustomers.DataSource = result;
            }
            catch (Exception)
            {
                Form1.Report(this, "Không tìm thấy khách hàng phù hợp!");
            }
        }

        // Hàm phụ trợ: Xóa trắng các ô nhập liệu
        private void ClearInputs()
        {
            txtCustomerId.Text = "";
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            txtAddress.Text = "";
            txtRewardPoints.Text = "0";
            if (cboMembershipRank.Items.Count > 0)
            {
                cboMembershipRank.SelectedIndex = 0;
            }
        }
    }

    // Lớp DTO trung gian tại Client hứng dữ liệu JSON trả về từ Server
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
