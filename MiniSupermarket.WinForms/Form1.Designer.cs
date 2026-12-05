namespace MiniSupermarket.WinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblHeading = new Label();
            lblSubtitle = new Label();
            btnOpenCategories = new Button();
            btnOpenCustomers = new Button();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = false;
            lblHeading.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblHeading.Location = new Point(24, 28);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(432, 34);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI";
            lblHeading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = false;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(24, 65);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(432, 22);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Chọn phân hệ nghiệp vụ để bắt đầu làm việc";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnOpenCategories
            // 
            btnOpenCategories.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnOpenCategories.Location = new Point(70, 112);
            btnOpenCategories.Name = "btnOpenCategories";
            btnOpenCategories.Size = new Size(340, 54);
            btnOpenCategories.TabIndex = 2;
            btnOpenCategories.Text = "Quản lý Danh mục Nhóm hàng (Categories)";
            btnOpenCategories.UseVisualStyleBackColor = true;
            btnOpenCategories.Click += btnOpenCategories_Click;
            // 
            // btnOpenCustomers
            // 
            btnOpenCustomers.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnOpenCustomers.Location = new Point(70, 184);
            btnOpenCustomers.Name = "btnOpenCustomers";
            btnOpenCustomers.Size = new Size(340, 54);
            btnOpenCustomers.TabIndex = 3;
            btnOpenCustomers.Text = "Quản lý Khách hàng Thân thiết (Customers)";
            btnOpenCustomers.UseVisualStyleBackColor = true;
            btnOpenCustomers.Click += btnOpenCustomers_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 275);
            Controls.Add(lblHeading);
            Controls.Add(lblSubtitle);
            Controls.Add(btnOpenCategories);
            Controls.Add(btnOpenCustomers);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MiniSupermarket - Trang chủ";
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeading;
        private Label lblSubtitle;
        private Button btnOpenCategories;
        private Button btnOpenCustomers;
    }
}
