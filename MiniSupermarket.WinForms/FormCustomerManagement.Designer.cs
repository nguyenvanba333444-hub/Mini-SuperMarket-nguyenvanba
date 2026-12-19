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
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlSearch = new Panel();
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvCustomers = new DataGridView();
            pnlDetail = new Panel();
            lblDetailTitle = new Label();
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
            pnlHeader.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlDetail.SuspendLayout();
            SuspendLayout();

            // Header
            pnlHeader.Name = "pnlHeader";
            pnlHeader.BackColor = Color.FromArgb(0, 121, 107);
            pnlHeader.Location = new Point(0, 0); pnlHeader.Size = new Size(1000, 70);
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.Controls.Add(lblTitle); pnlHeader.Controls.Add(lblSubtitle);
            lblTitle.AutoSize = true; lblTitle.Location = new Point(24, 8);
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold); lblTitle.ForeColor = Color.White;
            lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG";
            lblSubtitle.AutoSize = true; lblSubtitle.Location = new Point(26, 42);
            lblSubtitle.Font = new Font("Segoe UI", 9.5F); lblSubtitle.ForeColor = Color.FromArgb(178, 223, 219);
            lblSubtitle.Text = "Mini SuperMarket";

            // Thanh tìm kiếm
            pnlSearch.BackColor = Color.White;
            pnlSearch.Location = new Point(24, 90); pnlSearch.Size = new Size(952, 50);
            pnlSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearch.Controls.Add(lblKeyword); pnlSearch.Controls.Add(txtKeyword);
            pnlSearch.Controls.Add(btnSearch); pnlSearch.Controls.Add(btnLoad);
            lblKeyword.AutoSize = true; lblKeyword.Location = new Point(14, 14); lblKeyword.Text = "Tên / SĐT:";
            txtKeyword.Name = "txtKeyword"; txtKeyword.Location = new Point(100, 11); txtKeyword.Size = new Size(380, 27);
            txtKeyword.BorderStyle = BorderStyle.FixedSingle;
            btnSearch.Name = "btnSearch"; btnSearch.Text = "Tìm kiếm"; btnSearch.Location = new Point(495, 8); btnSearch.Size = new Size(110, 34);
            btnSearch.Click += btnSearch_Click;
            btnLoad.Name = "btnLoad"; btnLoad.Text = "Tải lại"; btnLoad.Location = new Point(615, 8); btnLoad.Size = new Size(110, 34);
            btnLoad.Click += btnLoad_Click;

            // Bảng dữ liệu
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.Location = new Point(24, 152); dgvCustomers.Size = new Size(952, 260);
            dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // Khung thông tin chi tiết
            pnlDetail.BackColor = Color.White;
            pnlDetail.Location = new Point(24, 426); pnlDetail.Size = new Size(952, 214);
            pnlDetail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDetail.Controls.Add(lblDetailTitle);
            pnlDetail.Controls.Add(lblId); pnlDetail.Controls.Add(txtCustomerId);
            pnlDetail.Controls.Add(lblName); pnlDetail.Controls.Add(txtCustomerName);
            pnlDetail.Controls.Add(lblPhone); pnlDetail.Controls.Add(txtPhoneNumber);
            pnlDetail.Controls.Add(lblAddress); pnlDetail.Controls.Add(txtAddress);
            pnlDetail.Controls.Add(lblPoints); pnlDetail.Controls.Add(txtRewardPoints);
            pnlDetail.Controls.Add(lblRank); pnlDetail.Controls.Add(cboMembershipRank);
            pnlDetail.Controls.Add(btnAdd); pnlDetail.Controls.Add(btnUpdate); pnlDetail.Controls.Add(btnDelete);

            lblDetailTitle.AutoSize = true; lblDetailTitle.Location = new Point(14, 8);
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblDetailTitle.ForeColor = Color.FromArgb(0, 121, 107);
            lblDetailTitle.Text = "Thông tin khách hàng";

            lblId.AutoSize = true; lblId.Location = new Point(16, 46); lblId.Text = "Mã KH:";
            txtCustomerId.Name = "txtCustomerId"; txtCustomerId.Location = new Point(130, 43); txtCustomerId.Size = new Size(120, 27);
            txtCustomerId.ReadOnly = true; txtCustomerId.BorderStyle = BorderStyle.FixedSingle; txtCustomerId.BackColor = Color.FromArgb(238, 238, 238);

            lblName.AutoSize = true; lblName.Location = new Point(16, 82); lblName.Text = "Họ tên:";
            txtCustomerName.Name = "txtCustomerName"; txtCustomerName.Location = new Point(130, 79); txtCustomerName.Size = new Size(310, 27);
            txtCustomerName.BorderStyle = BorderStyle.FixedSingle;

            lblPhone.AutoSize = true; lblPhone.Location = new Point(16, 118); lblPhone.Text = "Số điện thoại:";
            txtPhoneNumber.Name = "txtPhoneNumber"; txtPhoneNumber.Location = new Point(130, 115); txtPhoneNumber.Size = new Size(310, 27);
            txtPhoneNumber.BorderStyle = BorderStyle.FixedSingle;

            lblAddress.AutoSize = true; lblAddress.Location = new Point(16, 154); lblAddress.Text = "Địa chỉ:";
            txtAddress.Name = "txtAddress"; txtAddress.Location = new Point(130, 151); txtAddress.Size = new Size(310, 27);
            txtAddress.BorderStyle = BorderStyle.FixedSingle;

            lblPoints.AutoSize = true; lblPoints.Location = new Point(490, 46); lblPoints.Text = "Điểm tích lũy:";
            txtRewardPoints.Name = "txtRewardPoints"; txtRewardPoints.Location = new Point(610, 43); txtRewardPoints.Size = new Size(140, 27);
            txtRewardPoints.BorderStyle = BorderStyle.FixedSingle; txtRewardPoints.Text = "0";

            lblRank.AutoSize = true; lblRank.Location = new Point(490, 82); lblRank.Text = "Hạng thẻ:";
            cboMembershipRank.Name = "cboMembershipRank"; cboMembershipRank.Location = new Point(610, 79); cboMembershipRank.Size = new Size(140, 28);
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.SelectedIndex = 0;

            btnAdd.Name = "btnAdd"; btnAdd.Text = "Thêm"; btnAdd.Location = new Point(490, 150); btnAdd.Size = new Size(120, 40); btnAdd.Click += btnAdd_Click;
            btnUpdate.Name = "btnUpdate"; btnUpdate.Text = "Sửa"; btnUpdate.Location = new Point(620, 150); btnUpdate.Size = new Size(120, 40); btnUpdate.Click += btnUpdate_Click;
            btnDelete.Name = "btnDelete"; btnDelete.Text = "Xóa"; btnDelete.Location = new Point(750, 150); btnDelete.Size = new Size(180, 40); btnDelete.Click += btnDelete_Click;

            // Form
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(244, 246, 248);
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1000, 664);
            MinimumSize = new Size(1016, 703);
            Controls.Add(pnlHeader); Controls.Add(pnlSearch); Controls.Add(dgvCustomers); Controls.Add(pnlDetail);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Khách hàng";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            pnlHeader.ResumeLayout(false); pnlHeader.PerformLayout();
            pnlSearch.ResumeLayout(false); pnlSearch.PerformLayout();
            pnlDetail.ResumeLayout(false); pnlDetail.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlSearch;
        private Label lblKeyword;
        private TextBox txtKeyword;
        private Button btnSearch;
        private Button btnLoad;
        private DataGridView dgvCustomers;
        private Panel pnlDetail;
        private Label lblDetailTitle;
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
