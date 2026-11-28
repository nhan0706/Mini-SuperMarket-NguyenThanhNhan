namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            dgvCustomers = new DataGridView();
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            txtKeyword = new TextBox();
            cboMembershipRank = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // dgvCustomers
            // 
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(50, 48);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.Size = new Size(313, 150);
            dgvCustomers.TabIndex = 0;
            // 
            // txtCustomerId
            // 
            txtCustomerId.Location = new Point(411, 48);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(247, 23);
            txtCustomerId.TabIndex = 1;

            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(411, 87);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(247, 23);
            txtCustomerName.TabIndex = 2;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(411, 128);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(247, 23);
            txtPhoneNumber.TabIndex = 3;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(411, 157);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(247, 23);
            txtAddress.TabIndex = 4;
            // 
            // txtRewardPoints
            // 
            txtRewardPoints.Location = new Point(411, 186);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(247, 23);
            txtRewardPoints.TabIndex = 5;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(290, 19);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(368, 23);
            txtKeyword.TabIndex = 6;
            // 
            // cboMembershipRank
            // 
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(50, 230);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(121, 23);
            cboMembershipRank.TabIndex = 7;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(50, 19);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 23);
            btnLoad.TabIndex = 8;
            btnLoad.Text = "tai lai";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(411, 230);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "them";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(502, 230);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "cap nhat";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(583, 230);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "xoa";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(200, 19);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 12;
            btnSearch.Text = "tim kiem";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // FormCustomerManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(cboMembershipRank);
            Controls.Add(txtKeyword);
            Controls.Add(txtRewardPoints);
            Controls.Add(txtAddress);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtCustomerName);
            Controls.Add(txtCustomerId);
            Controls.Add(dgvCustomers);
            Name = "FormCustomerManagement";
            Text = "FormCustomerManagement";
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCustomers;
        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private TextBox txtKeyword;
        private ComboBox cboMembershipRank;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
    }
}