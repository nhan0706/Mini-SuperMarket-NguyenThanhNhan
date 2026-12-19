#nullable enable
namespace MiniSupermarket.WinForms;

partial class FormPOS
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
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(20),
            BackColor = UiTheme.CanvasBg
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Left Card (64%) - Quét mã vạch & Giỏ hàng
        var leftCard = new RoundedCard
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            Margin = new Padding(0, 0, 14, 0)
        };

        var leftLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = UiTheme.Surface
        };
        leftLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblCartTitle = new Label
        {
            Text = "GIỎ HÀNG THANH TOÁN",
            AutoSize = true,
            Font = UiTheme.FontSemiBold(9.5F),
            ForeColor = UiTheme.PrimaryPressed,
            Margin = new Padding(0, 0, 0, 10)
        };

        var scanBar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12)
        };
        scanBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        scanBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
        scanBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
        scanBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var lblBarcode = new Label
        {
            Text = "Mã vạch:",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 7, 8, 6)
        };
        UiTheme.StyleFieldLabel(lblBarcode);

        txtBarcode = new TextBox
        {
            Name = "txtBarcode",
            Dock = DockStyle.Fill,
            PlaceholderText = "Quét mã vạch rồi nhấn Enter...",
            Margin = new Padding(0, 4, 8, 4)
        };
        UiTheme.StyleTextBox(txtBarcode);
        txtBarcode.Font = UiTheme.FontMono(9.75F);

        cboQuickProduct = new ComboBox
        {
            Name = "cboQuickProduct",
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, 4, 8, 4)
        };
        UiTheme.StyleComboBox(cboQuickProduct);

        btnQuickAdd = new Button
        {
            Name = "btnQuickAdd",
            Text = "+ Thêm SP",
            AutoSize = true,
            Margin = new Padding(0, 1, 0, 1)
        };
        UiTheme.StyleButton(btnQuickAdd, ButtonVariant.Primary);
        btnQuickAdd.MinimumSize = new Size(96, 34);

        scanBar.Controls.Add(lblBarcode, 0, 0);
        scanBar.Controls.Add(txtBarcode, 1, 0);
        scanBar.Controls.Add(cboQuickProduct, 2, 0);
        scanBar.Controls.Add(btnQuickAdd, 3, 0);

        dgvCart = new DataGridView
        {
            Name = "dgvCart",
            Dock = DockStyle.Fill
        };
        UiTheme.StyleGrid(dgvCart);

        var cartFooter = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0, 12, 0, 0)
        };

        btnIncreaseQty = new Button { Name = "btnIncreaseQty", Text = "+ Tăng SL", AutoSize = true, Margin = new Padding(0, 0, 8, 0) };
        UiTheme.StyleButton(btnIncreaseQty, ButtonVariant.Secondary);
        btnIncreaseQty.MinimumSize = new Size(92, 34);

        btnDecreaseQty = new Button { Name = "btnDecreaseQty", Text = "− Giảm SL", AutoSize = true, Margin = new Padding(0, 0, 8, 0) };
        UiTheme.StyleButton(btnDecreaseQty, ButtonVariant.Ghost);
        btnDecreaseQty.MinimumSize = new Size(92, 34);

        btnRemoveLine = new Button { Name = "btnRemoveLine", Text = "Xóa dòng", AutoSize = true, Margin = new Padding(0, 0, 16, 0) };
        UiTheme.StyleButton(btnRemoveLine, ButtonVariant.SoftDanger);
        btnRemoveLine.MinimumSize = new Size(92, 34);

        btnOrderHistory = new Button { Name = "btnOrderHistory", Text = "Lịch sử hóa đơn", AutoSize = true, Margin = Padding.Empty };
        UiTheme.StyleButton(btnOrderHistory, ButtonVariant.Ghost);
        btnOrderHistory.MinimumSize = new Size(134, 34);

        cartFooter.Controls.AddRange([btnIncreaseQty, btnDecreaseQty, btnRemoveLine, btnOrderHistory]);

        leftLayout.Controls.Add(lblCartTitle, 0, 0);
        leftLayout.Controls.Add(scanBar, 0, 1);
        leftLayout.Controls.Add(dgvCart, 0, 2);
        leftLayout.Controls.Add(cartFooter, 0, 3);
        leftCard.Controls.Add(leftLayout);

        // Right Card (36%) - Khách hàng & Thanh toán
        var rightCard = new RoundedCard
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            Margin = Padding.Empty
        };

        var rightLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 10,
            BackColor = UiTheme.Surface
        };
        rightLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (int i = 0; i < 9; i++) rightLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var lblSectionCustomer = new Label
        {
            Text = "KHÁCH HÀNG THÀNH VIÊN",
            AutoSize = true,
            Font = UiTheme.FontSemiBold(9.5F),
            ForeColor = UiTheme.PrimaryPressed,
            Margin = new Padding(0, 0, 0, 8)
        };

        var phoneRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8)
        };
        phoneRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        phoneRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        txtCustomerPhone = new TextBox
        {
            Name = "txtCustomerPhone",
            Dock = DockStyle.Fill,
            PlaceholderText = "Nhập SĐT khách hàng (Enter)...",
            Margin = new Padding(0, 3, 8, 3)
        };
        UiTheme.StyleTextBox(txtCustomerPhone);

        btnFindCustomer = new Button { Name = "btnFindCustomer", Text = "Tìm SĐT", AutoSize = true, Margin = Padding.Empty };
        UiTheme.StyleButton(btnFindCustomer, ButtonVariant.Secondary);
        btnFindCustomer.MinimumSize = new Size(82, 32);

        phoneRow.Controls.Add(txtCustomerPhone, 0, 0);
        phoneRow.Controls.Add(btnFindCustomer, 1, 0);

        cboCustomer = new ComboBox
        {
            Name = "cboCustomer",
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, 0, 0, 8)
        };
        UiTheme.StyleComboBox(cboCustomer);

        var customerPill = new RoundedCard
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            CornerRadius = 8,
            FillColor = UiTheme.SurfaceMuted,
            BorderColor = UiTheme.Border,
            Padding = new Padding(12, 8, 12, 8),
            Margin = new Padding(0, 0, 0, 14)
        };
        lblCustomerName = new Label
        {
            Name = "lblCustomerName",
            Text = "Khách vãng lai",
            Dock = DockStyle.Fill,
            AutoSize = true,
            Font = UiTheme.FontSemiBold(9.25F),
            ForeColor = UiTheme.TextPrimary,
            BackColor = Color.Transparent
        };
        customerPill.Controls.Add(lblCustomerName);

        // Total Summary Highlight Box
        var totalBox = new RoundedCard
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            CornerRadius = 10,
            FillColor = UiTheme.PrimarySoft,
            BorderColor = UiTheme.PrimaryBorder,
            Padding = new Padding(16, 12, 16, 12),
            Margin = new Padding(0, 0, 0, 14)
        };
        var totalStack = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, AutoSize = true, BackColor = Color.Transparent };
        var lblTotalCaption = new Label
        {
            Text = "TỔNG TIỀN THANH TOÁN",
            AutoSize = true,
            Font = UiTheme.FontSemiBold(8.5F),
            ForeColor = UiTheme.PrimaryHover,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 2)
        };
        lblTotalAmount = new Label
        {
            Name = "lblTotalAmount",
            Text = "0 đ",
            AutoSize = true,
            Font = UiTheme.FontDisplay(22F, FontStyle.Bold),
            ForeColor = UiTheme.PrimaryPressed,
            BackColor = Color.Transparent
        };
        totalStack.Controls.Add(lblTotalCaption, 0, 0);
        totalStack.Controls.Add(lblTotalAmount, 0, 1);
        totalBox.Controls.Add(totalStack);

        var lblCashCaption = new Label
        {
            Text = "Tiền khách đưa (₫)",
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4)
        };
        UiTheme.StyleFieldLabel(lblCashCaption);

        txtCashReceived = new TextBox
        {
            Name = "txtCashReceived",
            Dock = DockStyle.Fill,
            PlaceholderText = "0",
            Margin = new Padding(0, 0, 0, 8)
        };
        UiTheme.StyleTextBox(txtCashReceived);
        txtCashReceived.Font = UiTheme.FontMono(11.5F, FontStyle.Bold);

        // Quick Cash Suggestion Chips
        var cashChips = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            Margin = new Padding(0, 0, 0, 10)
        };
        cashChips.Controls.Add(CreateCashChip("Đúng tiền", -1));
        cashChips.Controls.Add(CreateCashChip("50k", 50000));
        cashChips.Controls.Add(CreateCashChip("100k", 100000));
        cashChips.Controls.Add(CreateCashChip("200k", 200000));
        cashChips.Controls.Add(CreateCashChip("500k", 500000));

        var changeRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 16)
        };
        changeRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        changeRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        var lblChangeTitle = new Label
        {
            Text = "Tiền thừa trả khách:",
            AutoSize = true,
            Font = UiTheme.FontSemiBold(9.5F),
            ForeColor = UiTheme.TextSecondary,
            Anchor = AnchorStyles.Left
        };
        lblChange = new Label
        {
            Name = "lblChange",
            Text = "0 đ",
            AutoSize = true,
            Font = UiTheme.FontDisplay(12F, FontStyle.Bold),
            ForeColor = UiTheme.TextPrimary,
            Anchor = AnchorStyles.Right
        };
        changeRow.Controls.Add(lblChangeTitle, 0, 0);
        changeRow.Controls.Add(lblChange, 1, 0);

        var actionButtons = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            ColumnCount = 1,
            RowCount = 2,
            AutoSize = true
        };
        btnCheckout = new Button
        {
            Name = "btnCheckout",
            Text = "THANH TOÁN (F9)",
            Dock = DockStyle.Top,
            Height = 48,
            Margin = new Padding(0, 0, 0, 8)
        };
        UiTheme.StyleButton(btnCheckout, ButtonVariant.Primary);
        btnCheckout.Font = UiTheme.FontDisplay(11F, FontStyle.Bold);

        btnClearCart = new Button
        {
            Name = "btnClearCart",
            Text = "HỦY GIỎ HÀNG",
            Dock = DockStyle.Top,
            Height = 40,
            Margin = Padding.Empty
        };
        UiTheme.StyleButton(btnClearCart, ButtonVariant.SoftDanger);

        actionButtons.Controls.Add(btnCheckout, 0, 0);
        actionButtons.Controls.Add(btnClearCart, 0, 1);

        rightLayout.Controls.Add(lblSectionCustomer, 0, 0);
        rightLayout.Controls.Add(phoneRow, 0, 1);
        rightLayout.Controls.Add(cboCustomer, 0, 2);
        rightLayout.Controls.Add(customerPill, 0, 3);
        rightLayout.Controls.Add(totalBox, 0, 4);
        rightLayout.Controls.Add(lblCashCaption, 0, 5);
        rightLayout.Controls.Add(txtCashReceived, 0, 6);
        rightLayout.Controls.Add(cashChips, 0, 7);
        rightLayout.Controls.Add(changeRow, 0, 8);
        rightLayout.Controls.Add(actionButtons, 0, 9);
        rightCard.Controls.Add(rightLayout);

        root.Controls.Add(leftCard, 0, 0);
        root.Controls.Add(rightCard, 1, 0);
        Controls.Add(root);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = UiTheme.CanvasBg;
        ClientSize = new Size(1060, 650);
        KeyPreview = true;
        Name = "FormPOS";
        Text = "Quầy bán hàng POS";

        Load += FormPOS_Load;
        KeyDown += FormPOS_KeyDown;
        txtBarcode.KeyDown += txtBarcode_KeyDown;
        txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
        btnFindCustomer.Click += btnFindCustomer_Click;
        btnQuickAdd.Click += btnQuickAdd_Click;
        btnIncreaseQty.Click += btnIncreaseQty_Click;
        btnDecreaseQty.Click += btnDecreaseQty_Click;
        btnRemoveLine.Click += btnRemoveLine_Click;
        btnOrderHistory.Click += btnOrderHistory_Click;
        txtCashReceived.TextChanged += txtCashReceived_TextChanged;
        btnCheckout.Click += btnCheckout_Click;
        btnClearCart.Click += btnClearCart_Click;
        cboCustomer.SelectedIndexChanged += cboCustomer_SelectedIndexChanged;
    }

    private Button CreateCashChip(string label, decimal amount)
    {
        var chip = new Button { Text = label, AutoSize = true, Margin = new Padding(0, 0, 6, 4) };
        UiTheme.StyleButton(chip, ButtonVariant.Ghost);
        chip.MinimumSize = new Size(56, 28);
        chip.Padding = new Padding(8, 0, 8, 0);
        chip.Font = UiTheme.FontSemiBold(8.5F);
        chip.Click += (_, _) => ApplyQuickCash(amount);
        return chip;
    }

    private TextBox txtBarcode = null!;
    private ComboBox cboQuickProduct = null!;
    private Button btnQuickAdd = null!;
    private DataGridView dgvCart = null!;
    private Button btnIncreaseQty = null!;
    private Button btnDecreaseQty = null!;
    private Button btnRemoveLine = null!;
    private Button btnOrderHistory = null!;
    private TextBox txtCustomerPhone = null!;
    private Button btnFindCustomer = null!;
    private ComboBox cboCustomer = null!;
    private Label lblCustomerName = null!;
    private Label lblTotalAmount = null!;
    private TextBox txtCashReceived = null!;
    private Label lblChange = null!;
    private Button btnCheckout = null!;
    private Button btnClearCart = null!;
}
