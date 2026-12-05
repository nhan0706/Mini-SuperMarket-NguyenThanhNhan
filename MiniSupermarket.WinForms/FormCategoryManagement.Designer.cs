namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblKeyword = new Label();
            lblId = new Label();
            lblCategoryName = new Label();
            lblDescription = new Label();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            txtCategoryName = new TextBox();
            txtKeyword = new TextBox();
            txtDescription = new TextBox();
            txtId = new TextBox();
            dgvCategories = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(24, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 25);
            lblTitle.TabIndex = 10;
            lblTitle.Text = "QUẢN LÝ DANH MỤC NHÓM HÀNG";
            // 
            // lblKeyword
            // 
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(24, 62);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(63, 15);
            lblKeyword.TabIndex = 11;
            lblKeyword.Text = "Tìm kiếm:";
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(95, 58);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Nhập tên nhóm hàng cần tìm...";
            txtKeyword.Size = new Size(255, 23);
            txtKeyword.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(360, 57);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(85, 26);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(455, 57);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(85, 26);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(24, 96);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(516, 330);
            dgvCategories.TabIndex = 3;
            dgvCategories.CellClick += dgvCategories_CellClick;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(564, 96);
            lblId.Name = "lblId";
            lblId.Size = new Size(95, 15);
            lblId.TabIndex = 12;
            lblId.Text = "Mã nhóm hàng:";
            // 
            // txtId
            // 
            txtId.Location = new Point(564, 116);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(275, 23);
            txtId.TabIndex = 4;
            // 
            // lblCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(564, 152);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(100, 15);
            lblCategoryName.TabIndex = 13;
            lblCategoryName.Text = "Tên nhóm hàng:";
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(564, 172);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(275, 23);
            txtCategoryName.TabIndex = 5;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(564, 208);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(45, 15);
            lblDescription.TabIndex = 14;
            lblDescription.Text = "Mô tả:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(564, 228);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(275, 80);
            txtDescription.TabIndex = 6;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(564, 330);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(85, 32);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(659, 330);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(85, 32);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(754, 330);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(85, 32);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // FormCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(865, 455);
            Controls.Add(lblTitle);
            Controls.Add(lblKeyword);
            Controls.Add(lblId);
            Controls.Add(lblCategoryName);
            Controls.Add(lblDescription);
            Controls.Add(dgvCategories);
            Controls.Add(txtId);
            Controls.Add(txtDescription);
            Controls.Add(txtKeyword);
            Controls.Add(txtCategoryName);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Danh mục Nhóm hàng - MiniSupermarket";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblKeyword;
        private Label lblId;
        private Label lblCategoryName;
        private Label lblDescription;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private TextBox txtCategoryName;
        private TextBox txtKeyword;
        private TextBox txtDescription;
        private TextBox txtId;
        private DataGridView dgvCategories;
    }
}
