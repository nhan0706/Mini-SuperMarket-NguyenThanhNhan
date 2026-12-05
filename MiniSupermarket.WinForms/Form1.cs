namespace MiniSupermarket.WinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            if (!string.IsNullOrEmpty(SessionManager.CurrentRole))
            {
                this.Text = $"MiniSupermarket - Trang chủ (Quyền: {SessionManager.CurrentRole})";
            }
        }

        private void btnOpenCategories_Click(object sender, EventArgs e)
        {
            using var form = new FormCategoryManagement();
            form.ShowDialog(this);
        }

        private void btnOpenCustomers_Click(object sender, EventArgs e)
        {
            using var form = new FormCustomerManagement();
            form.ShowDialog(this);
        }
    }
}
