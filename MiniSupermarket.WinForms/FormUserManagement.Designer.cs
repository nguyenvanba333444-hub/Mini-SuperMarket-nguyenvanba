namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvUsers = new DataGridView();
            pnlDetail = new Panel();
            lblDetailTitle = new Label();
            lblSelected = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblPasswordHint = new Label();
            lblRole = new Label();
            cboRole = new ComboBox();
            btnAddUser = new Button();
            btnResetPassword = new Button();
            btnToggleLock = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            pnlDetail.SuspendLayout();
            SuspendLayout();

            // ===== Danh sách nhân viên =====
            dgvUsers.Name = "dgvUsers";
            dgvUsers.Location = new Point(16, 16);
            dgvUsers.Size = new Size(672, 628);
            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;

            // ===== Khung nhập liệu & thao tác =====
            pnlDetail.BackColor = Color.White;
            pnlDetail.Location = new Point(700, 16);
            pnlDetail.Size = new Size(334, 628);
            pnlDetail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlDetail.Controls.Add(lblDetailTitle); pnlDetail.Controls.Add(lblSelected);
            pnlDetail.Controls.Add(lblUsername); pnlDetail.Controls.Add(txtUsername);
            pnlDetail.Controls.Add(lblFullName); pnlDetail.Controls.Add(txtFullName);
            pnlDetail.Controls.Add(lblPassword); pnlDetail.Controls.Add(txtPassword); pnlDetail.Controls.Add(lblPasswordHint);
            pnlDetail.Controls.Add(lblRole); pnlDetail.Controls.Add(cboRole);
            pnlDetail.Controls.Add(btnAddUser); pnlDetail.Controls.Add(btnResetPassword); pnlDetail.Controls.Add(btnToggleLock);

            lblDetailTitle.AutoSize = true; lblDetailTitle.Location = new Point(14, 10);
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblDetailTitle.ForeColor = Color.FromArgb(0, 121, 107);
            lblDetailTitle.Text = "Quản trị tài khoản";

            lblSelected.Name = "lblSelected";
            lblSelected.AutoSize = false; lblSelected.Location = new Point(16, 42); lblSelected.Size = new Size(302, 44);
            lblSelected.ForeColor = Color.FromArgb(84, 110, 122);
            lblSelected.Text = "Chọn một nhân viên trong danh sách để đặt lại mật khẩu hoặc khóa / mở khóa.";

            lblUsername.AutoSize = true; lblUsername.Location = new Point(16, 100); lblUsername.Text = "Tên đăng nhập:";
            txtUsername.Name = "txtUsername"; txtUsername.Location = new Point(16, 122); txtUsername.Size = new Size(302, 27);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;

            lblFullName.AutoSize = true; lblFullName.Location = new Point(16, 158); lblFullName.Text = "Họ và tên:";
            txtFullName.Name = "txtFullName"; txtFullName.Location = new Point(16, 180); txtFullName.Size = new Size(302, 27);
            txtFullName.BorderStyle = BorderStyle.FixedSingle;

            lblPassword.AutoSize = true; lblPassword.Location = new Point(16, 216); lblPassword.Text = "Mật khẩu:";
            txtPassword.Name = "txtPassword"; txtPassword.Location = new Point(16, 238); txtPassword.Size = new Size(302, 27);
            txtPassword.BorderStyle = BorderStyle.FixedSingle; txtPassword.UseSystemPasswordChar = true;
            lblPasswordHint.AutoSize = false; lblPasswordHint.Location = new Point(16, 268); lblPasswordHint.Size = new Size(302, 36);
            lblPasswordHint.ForeColor = Color.Gray; lblPasswordHint.Font = new Font("Segoe UI", 8.5F);
            lblPasswordHint.Text = "Tối thiểu 6 ký tự. Khi đặt lại mật khẩu: để trống = về mặc định 123456.";

            lblRole.AutoSize = true; lblRole.Location = new Point(16, 312); lblRole.Text = "Vai trò:";
            cboRole.Name = "cboRole"; cboRole.Location = new Point(16, 334); cboRole.Size = new Size(302, 28);
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;

            btnAddUser.Name = "btnAddUser"; btnAddUser.Text = "Tạo tài khoản mới";
            btnAddUser.Location = new Point(16, 388); btnAddUser.Size = new Size(302, 42); btnAddUser.Click += btnAddUser_Click;
            btnResetPassword.Name = "btnResetPassword"; btnResetPassword.Text = "Đặt lại mật khẩu";
            btnResetPassword.Location = new Point(16, 440); btnResetPassword.Size = new Size(302, 42); btnResetPassword.Click += btnResetPassword_Click;
            btnToggleLock.Name = "btnToggleLock"; btnToggleLock.Text = "Khóa / Mở khóa";
            btnToggleLock.Location = new Point(16, 492); btnToggleLock.Size = new Size(302, 42); btnToggleLock.Click += btnToggleLock_Click;

            // ===== Form =====
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(244, 245, 247);
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1050, 660);
            Controls.Add(dgvUsers); Controls.Add(pnlDetail);
            Name = "FormUserManagement";
            Text = "Quản trị Tài khoản";
            Load += FormUserManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            pnlDetail.ResumeLayout(false); pnlDetail.PerformLayout();
            ResumeLayout(false);
        }

        private DataGridView dgvUsers;
        private Panel pnlDetail;
        private Label lblDetailTitle;
        private Label lblSelected;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblPasswordHint;
        private Label lblRole;
        private ComboBox cboRole;
        private Button btnAddUser;
        private Button btnResetPassword;
        private Button btnToggleLock;
    }
}
