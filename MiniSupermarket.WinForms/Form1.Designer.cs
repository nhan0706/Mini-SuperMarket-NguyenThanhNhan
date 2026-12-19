namespace MiniSupermarket.WinForms;

partial class Form1
{
    private void InitializeComponent()
    {
        SuspendLayout();
        var shell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty
        };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 212));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var sidebar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
            Margin = Padding.Empty, Padding = new Padding(14, 19, 14, 14),
            BackColor = SystemColors.Control
        };
        sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var brand = new Label
        {
            Text = "Đời Sống Xanh", AutoSize = true, Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 14, FontStyle.Bold), Margin = new Padding(4, 0, 0, 20)
        };

        menu = new FlowLayoutPanel
        {
            Name = "menu", Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, AutoScroll = true, Margin = Padding.Empty, AccessibleName = "Phân hệ"
        };
        btnOpenCategories = new Button { Name = "btnOpenCategories", Text = "Nhóm hàng", TabIndex = 0 };
        btnOpenCustomers = new Button { Name = "btnOpenCustomers", Text = "Khách hàng", TabIndex = 1 };
        btnOpenProducts = new Button { Name = "btnOpenProducts", Text = "Sản phẩm và tồn kho", TabIndex = 2 };
        btnOpenOrders = new Button { Name = "btnOpenOrders", Text = "Hóa đơn", TabIndex = 3 };
        btnOpenOrderDetails = new Button { Name = "btnOpenOrderDetails", Text = "Chi tiết hóa đơn", TabIndex = 4 };
        btnOpenUsers = new Button { Name = "btnOpenUsers", Text = "Tài khoản nhân viên", TabIndex = 5 };
        menu.Controls.AddRange([btnOpenCategories, btnOpenCustomers, btnOpenProducts, btnOpenOrders, btnOpenOrderDetails, btnOpenUsers]);
        foreach (Button button in menu.Controls)
        {
            button.Width = 174;
            button.Height = 39;
            button.Margin = new Padding(0, 0, 0, 5);
            button.Padding = new Padding(8, 0, 0, 0);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.UseVisualStyleBackColor = true;
        }
        btnSignOut = new Button
        {
            Name = "btnSignOut", Text = "Đăng xuất", Dock = DockStyle.Fill,
            AutoSize = true, MinimumSize = new Size(0, 36), UseVisualStyleBackColor = true
        };
        sidebar.Controls.Add(brand, 0, 0);
        sidebar.Controls.Add(menu, 0, 1);
        sidebar.Controls.Add(btnSignOut, 0, 2);

        var workspace = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
            Padding = new Padding(14, 14, 14, 10), Margin = Padding.Empty,
            BackColor = SystemColors.Window
        };
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        workspace.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var header = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 8) };
        pageTitle = new Label
        {
            Name = "pageTitle", Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 16, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft
        };
        btnBack = new Button
        {
            Name = "btnBack", Text = "Quay lại", Dock = DockStyle.Right, Width = 94,
            UseVisualStyleBackColor = true, Visible = false
        };
        header.Controls.Add(pageTitle);
        header.Controls.Add(btnBack);

        pageHost = new Panel { Name = "pageHost", Dock = DockStyle.Fill, AutoScroll = true, Margin = Padding.Empty };
        feedback = new TableLayoutPanel
        {
            Name = "feedback", ColumnCount = 3, RowCount = 1, AutoSize = true,
            Dock = DockStyle.Fill, Padding = new Padding(8), Margin = new Padding(0, 8, 0, 0),
            BackColor = SystemColors.Info, Visible = false
        };
        feedback.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        feedback.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        feedback.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        feedbackText = new Label
        {
            Name = "feedbackText", AutoSize = true, Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft, ForeColor = SystemColors.InfoText
        };
        btnConfirm = new Button { Name = "btnConfirm", Text = "Xác nhận", AutoSize = true };
        btnDismiss = new Button { Name = "btnDismiss", Text = "Đóng", AutoSize = true };
        feedback.Controls.Add(feedbackText, 0, 0);
        feedback.Controls.Add(btnConfirm, 1, 0);
        feedback.Controls.Add(btnDismiss, 2, 0);

        workspace.Controls.Add(header, 0, 0);
        workspace.Controls.Add(pageHost, 0, 1);
        workspace.Controls.Add(feedback, 0, 2);
        shell.Controls.Add(sidebar, 0, 0);
        shell.Controls.Add(workspace, 1, 0);
        Controls.Add(shell);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1240, 740);
        MinimumSize = new Size(850, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Name = "Form1";
        Text = "Đời Sống Xanh";
        ResumeLayout(false);
    }

    private FlowLayoutPanel menu;
    private Label pageTitle;
    private Panel pageHost;
    private TableLayoutPanel feedback;
    private Label feedbackText;
    private Button btnBack, btnSignOut, btnConfirm, btnDismiss;
    private Button btnOpenCategories, btnOpenCustomers, btnOpenProducts, btnOpenOrders, btnOpenOrderDetails, btnOpenUsers;
}
