namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvCustomers = new DataGridView();
            lblId = new Label();
            txtCustomerId = new TextBox();
            lblName = new Label();
            txtCustomerName = new TextBox();
            lblPhone = new Label();
            txtPhoneNumber = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblPoints = new Label();
            txtRewardPoints = new TextBox();
            lblRank = new Label();
            cboMembershipRank = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            lblKeyword.AutoSize = true; lblKeyword.Location = new Point(12, 17); lblKeyword.Text = "Tên / SĐT:";
            txtKeyword.Name = "txtKeyword"; txtKeyword.Location = new Point(90, 14); txtKeyword.Size = new Size(300, 23);
            btnSearch.Name = "btnSearch"; btnSearch.Location = new Point(400, 12); btnSearch.Size = new Size(90, 28); btnSearch.Text = "Tìm kiếm"; btnSearch.Click += btnSearch_Click;
            btnLoad.Name = "btnLoad"; btnLoad.Location = new Point(500, 12); btnLoad.Size = new Size(90, 28); btnLoad.Text = "Tải lại"; btnLoad.Click += btnLoad_Click;

            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.Location = new Point(12, 50); dgvCustomers.Size = new Size(836, 250);
            dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            lblId.AutoSize = true; lblId.Location = new Point(12, 322); lblId.Text = "Mã KH:";
            txtCustomerId.Name = "txtCustomerId"; txtCustomerId.Location = new Point(110, 319); txtCustomerId.Size = new Size(100, 23); txtCustomerId.ReadOnly = true;

            lblName.AutoSize = true; lblName.Location = new Point(12, 357); lblName.Text = "Họ tên:";
            txtCustomerName.Name = "txtCustomerName"; txtCustomerName.Location = new Point(110, 354); txtCustomerName.Size = new Size(300, 23);

            lblPhone.AutoSize = true; lblPhone.Location = new Point(12, 392); lblPhone.Text = "Số điện thoại:";
            txtPhoneNumber.Name = "txtPhoneNumber"; txtPhoneNumber.Location = new Point(110, 389); txtPhoneNumber.Size = new Size(300, 23);

            lblAddress.AutoSize = true; lblAddress.Location = new Point(12, 427); lblAddress.Text = "Địa chỉ:";
            txtAddress.Name = "txtAddress"; txtAddress.Location = new Point(110, 424); txtAddress.Size = new Size(300, 23);

            lblPoints.AutoSize = true; lblPoints.Location = new Point(450, 322); lblPoints.Text = "Điểm tích lũy:";
            txtRewardPoints.Name = "txtRewardPoints"; txtRewardPoints.Location = new Point(550, 319); txtRewardPoints.Size = new Size(120, 23); txtRewardPoints.Text = "0";

            lblRank.AutoSize = true; lblRank.Location = new Point(450, 357); lblRank.Text = "Hạng thẻ:";
            cboMembershipRank.Name = "cboMembershipRank"; cboMembershipRank.Location = new Point(550, 354); cboMembershipRank.Size = new Size(120, 23);
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.SelectedIndex = 0;

            btnAdd.Name = "btnAdd"; btnAdd.Location = new Point(450, 420); btnAdd.Size = new Size(90, 30); btnAdd.Text = "Thêm"; btnAdd.Click += btnAdd_Click;
            btnUpdate.Name = "btnUpdate"; btnUpdate.Location = new Point(550, 420); btnUpdate.Size = new Size(90, 30); btnUpdate.Text = "Sửa"; btnUpdate.Click += btnUpdate_Click;
            btnDelete.Name = "btnDelete"; btnDelete.Location = new Point(650, 420); btnDelete.Size = new Size(90, 30); btnDelete.Text = "Xóa"; btnDelete.Click += btnDelete_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 480);
            Controls.Add(lblKeyword); Controls.Add(txtKeyword); Controls.Add(btnSearch); Controls.Add(btnLoad);
            Controls.Add(dgvCustomers);
            Controls.Add(lblId); Controls.Add(txtCustomerId);
            Controls.Add(lblName); Controls.Add(txtCustomerName);
            Controls.Add(lblPhone); Controls.Add(txtPhoneNumber);
            Controls.Add(lblAddress); Controls.Add(txtAddress);
            Controls.Add(lblPoints); Controls.Add(txtRewardPoints);
            Controls.Add(lblRank); Controls.Add(cboMembershipRank);
            Controls.Add(btnAdd); Controls.Add(btnUpdate); Controls.Add(btnDelete);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Khách hàng";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblKeyword;
        private TextBox txtKeyword;
        private Button btnSearch;
        private Button btnLoad;
        private DataGridView dgvCustomers;
        private Label lblId;
        private TextBox txtCustomerId;
        private Label lblName;
        private TextBox txtCustomerName;
        private Label lblPhone;
        private TextBox txtPhoneNumber;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblPoints;
        private TextBox txtRewardPoints;
        private Label lblRank;
        private ComboBox cboMembershipRank;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
    }
}
