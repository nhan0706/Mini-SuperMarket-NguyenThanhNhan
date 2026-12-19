using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        public FormCategoryManagement()
        {
            InitializeComponent();
            DirectoryLayout.Arrange(this, lblTitle, dgvCategories, [lblKeyword, txtKeyword, btnSearch, btnLoad],
                [lblId, txtId, lblCategoryName, txtCategoryName, lblDescription, txtDescription], [btnAdd, btnUpdate, btnDelete]);
            txtCategoryName.MaxLength = 100;
            txtDescription.MaxLength = 255;
        }

        // Bổ sung phương thức cấu hình HttpClient có gắn kèm Token bảo mật
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7123/api/")
            };

            // Đính kèm Token vào Header theo chuẩn Bearer Authentication
            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        // Sự kiện Form vừa bật lên: Phân quyền giao diện và tự động tải dữ liệu từ API lên bảng
        private async void FormCategoryManagement_Load(object sender, EventArgs e)
        {
            var isAdmin = SessionManager.CurrentRole == "Admin";
            var canEdit = SessionManager.CurrentRole is "Admin" or "Warehouse";

            btnAdd.Visible = btnAdd.Enabled = canEdit;
            btnUpdate.Visible = btnUpdate.Enabled = canEdit;
            btnDelete.Visible = btnDelete.Enabled = isAdmin;

            // Hiển thị thông tin vai trò đang đăng nhập trên tiêu đề Form
            this.Text = $"Quản lý Danh mục Nhóm hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

            await LoadDataAsync();
        }

        // Hàm dùng chung: Gọi API GET lấy danh sách và đổ lên DataGridView
        private async Task LoadDataAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient(); // Sử dụng client đã gắn Bearer Token
                var categories = await client.GetFromJsonAsync<List<CategoryDto>>("categories");
                dgvCategories.DataSource = categories; // Gán nguồn dữ liệu cho bảng hiển thị
                ApplyColumnHeaders();
            }
            catch (Exception ex)
            {
                FormMainShell.Report(this, "Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message);
            }
        }

        // Nút Tải lại dữ liệu (Refresh)
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Sự kiện khi click vào một dòng trên DataGridView: Đưa dữ liệu lên các ô nhập (TextBox) để chuẩn bị Sửa/Xóa
        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                txtId.Text = row.Cells["CategoryId"].Value?.ToString() ?? string.Empty;
                txtCategoryName.Text = row.Cells["CategoryName"].Value?.ToString() ?? string.Empty;
                txtDescription.Text = row.Cells["Description"]?.Value?.ToString() ?? string.Empty;
            }
        }

        // Nút THÊM MỚI (CREATE): Gửi dữ liệu POST lên Web API
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var newCat = new
                {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };
                // Gửi request POST kèm theo đối tượng dạng JSON
                var response = await client.PostAsJsonAsync("categories", newCat);
                if (response.IsSuccessStatusCode)
                {
                    FormMainShell.Report(this, "Thêm mới thành công!");
                    await LoadDataAsync(); // Tải lại danh sách mới
                    ClearInputs();         // Xóa sạch ô nhập
                }
                else
                {
                    var message = await ApiClientService.ReadErrorAsync(response, "Thêm mới thất bại!");
                    FormMainShell.Report(this, message);
                }
            }
            catch (Exception ex)
            {
                FormMainShell.Report(this, "Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message);
            }
        }

        // Nút CẬP NHẬT (UPDATE): Gửi dữ liệu PUT lên Web API theo ID
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                FormMainShell.Report(this, "Vui lòng chọn nhóm hàng cần sửa!");
                return;
            }
            try
            {
                using var client = GetAuthenticatedClient();
                int id = int.Parse(txtId.Text);
                var updateCat = new
                {
                    CategoryId = id,
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };
                // Gửi request PUT kèm ID trên đường dẫn URI
                var response = await client.PutAsJsonAsync($"categories/{id}", updateCat);
                if (response.IsSuccessStatusCode)
                {
                    FormMainShell.Report(this, "Cập nhật thành công!");
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    var message = await ApiClientService.ReadErrorAsync(response, "Cập nhật thất bại!");
                    FormMainShell.Report(this, message);
                }
            }
            catch (Exception ex)
            {
                FormMainShell.Report(this, "Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message);
            }
        }

        // Nút XÓA (DELETE): Gửi request DELETE lên Web API theo ID
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                FormMainShell.Report(this, "Vui lòng chọn nhóm hàng cần xóa!");
                return;
            }
            int id = int.Parse(txtId.Text);
            if (await FormMainShell.ConfirmAsync(this, $"Bạn có chắc muốn xóa nhóm hàng ID = {id}?"))
            {
                try
                {
                    using var client = GetAuthenticatedClient();
                    var response = await client.DeleteAsync($"categories/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        FormMainShell.Report(this, "Xóa thành công!");
                        await LoadDataAsync();
                        ClearInputs();
                    }
                    else
                    {
                        var message = await ApiClientService.ReadErrorAsync(response, "Xóa thất bại!");
                        FormMainShell.Report(this, message);
                    }
                }
                catch (Exception ex)
                {
                    FormMainShell.Report(this, "Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message);
                }
            }
        }

        // Nút TÌM KIẾM (SEARCH): Gọi API lọc danh mục theo từ khóa Query String
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadDataAsync(); // Nếu ô tìm kiếm trống thì tải lại toàn bộ
                return;
            }
            try
            {
                using var client = GetAuthenticatedClient();
                // Gọi API dạng: GET /api/categories/search?keyword=abc
                var result = await client.GetFromJsonAsync<List<CategoryDto>>($"categories/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCategories.DataSource = result;
            }
            catch (Exception)
            {
                FormMainShell.Report(this, "Không tìm thấy kết quả phù hợp!");
            }
        }

        // Hàm phụ trợ: Xóa trắng các ô nhập liệu sau khi thao tác xong
        private void ClearInputs()
        {
            txtId.Text = "";
            txtCategoryName.Text = "";
            txtDescription.Text = "";
        }

        private void ApplyColumnHeaders()
        {
            if (dgvCategories.Columns["CategoryId"] is { } idCol)
            {
                idCol.HeaderText = "Mã nhóm";
                idCol.FillWeight = 55;
            }
            if (dgvCategories.Columns["CategoryName"] is { } nameCol)
            {
                nameCol.HeaderText = "Tên nhóm hàng";
                nameCol.FillWeight = 135;
            }
            if (dgvCategories.Columns["Description"] is { } descCol)
            {
                descCol.HeaderText = "Mô tả";
                descCol.FillWeight = 160;
            }
        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }
    }

    // Lớp DTO trung gian tại Client hứng dữ liệu JSON trả về từ Server
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
