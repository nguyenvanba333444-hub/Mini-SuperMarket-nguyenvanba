namespace MiniSupermarket.WinForms
{
    partial class FormLogin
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
            lblUser = new Label();
            txtUser = new TextBox();
            lblPass = new Label();
            txtPass = new TextBox();
            btnLogin = new Button();
            lblHint = new Label();
            pnlHeader.SuspendLayout();
            SuspendLayout();

            pnlHeader.BackColor = Color.FromArgb(0, 121, 107);
            pnlHeader.Location = new Point(0, 0); pnlHeader.Size = new Size(440, 130);
            pnlHeader.Controls.Add(lblTitle); pnlHeader.Controls.Add(lblSubtitle);

            lblTitle.Text = "MINI SUPERMARKET";
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = false; lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(0, 28); lblTitle.Size = new Size(440, 45);

            lblSubtitle.Text = "Đăng nhập hệ thống quản lý";
            lblSubtitle.Font = new Font("Segoe UI", 11F);
            lblSubtitle.ForeColor = Color.FromArgb(178, 223, 219);
            lblSubtitle.AutoSize = false; lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitle.Location = new Point(0, 78); lblSubtitle.Size = new Size(440, 28);

            lblUser.AutoSize = true; lblUser.Location = new Point(50, 158); lblUser.Text = "Tài khoản";
            lblUser.ForeColor = Color.FromArgb(55, 71, 79);
            txtUser.Name = "txtUser"; txtUser.Location = new Point(50, 184); txtUser.Size = new Size(340, 29);
            txtUser.Font = new Font("Segoe UI", 11F); txtUser.BorderStyle = BorderStyle.FixedSingle;

            lblPass.AutoSize = true; lblPass.Location = new Point(50, 232); lblPass.Text = "Mật khẩu";
            lblPass.ForeColor = Color.FromArgb(55, 71, 79);
            txtPass.Name = "txtPass"; txtPass.Location = new Point(50, 258); txtPass.Size = new Size(340, 29);
            txtPass.Font = new Font("Segoe UI", 11F); txtPass.BorderStyle = BorderStyle.FixedSingle;
            txtPass.UseSystemPasswordChar = true;

            btnLogin.Name = "btnLogin"; btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.Location = new Point(50, 318); btnLogin.Size = new Size(340, 46);
            btnLogin.Click += btnLogin_Click;

            lblHint.Text = "Mật khẩu mẫu: 123456\nadmin01 (Admin)  |  cashier01 (Cashier)\nware01 (Warehouse)";
            lblHint.ForeColor = Color.Gray;
            lblHint.Font = new Font("Segoe UI", 9F);
            lblHint.AutoSize = false; lblHint.TextAlign = ContentAlignment.MiddleCenter;
            lblHint.Location = new Point(50, 378); lblHint.Size = new Size(340, 62);

            AutoScaleMode = AutoScaleMode.None;
            AcceptButton = btnLogin;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(440, 450);
            Controls.Add(pnlHeader);
            Controls.Add(lblUser); Controls.Add(txtUser);
            Controls.Add(lblPass); Controls.Add(txtPass);
            Controls.Add(btnLogin); Controls.Add(lblHint);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập hệ thống";
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUser;
        private TextBox txtUser;
        private Label lblPass;
        private TextBox txtPass;
        private Button btnLogin;
        private Label lblHint;
    }
}
