namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            lblLogo = new Label();
            flowMenu = new FlowLayoutPanel();
            btnPOS = new Button();
            btnCategory = new Button();
            btnProduct = new Button();
            btnCustomer = new Button();
            btnReports = new Button();
            btnUserManage = new Button();
            panelUserFooter = new Panel();
            btnLogout = new Button();
            panelTopHeader = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            panelMainContent = new Panel();
            panelSidebar.SuspendLayout();
            flowMenu.SuspendLayout();
            panelUserFooter.SuspendLayout();
            panelTopHeader.SuspendLayout();
            SuspendLayout();

            // ===== Thanh điều hướng bên trái (Left Sidebar) =====
            panelSidebar.Name = "panelSidebar";
            panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Width = 230;
            panelSidebar.Controls.Add(flowMenu);        // Fill: add trước (nằm trên cùng z-order, được dock sau cùng)
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(panelUserFooter);

            lblLogo.Name = "lblLogo";
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Height = 70;
            lblLogo.Text = "🛒 MiniMart POS";
            lblLogo.ForeColor = Color.White;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // Vùng chứa các nút menu: nút bị ẩn (Visible = false) sẽ tự thu gọn, không để lại khoảng trống
            flowMenu.Name = "flowMenu";
            flowMenu.Dock = DockStyle.Fill;
            flowMenu.BackColor = Color.FromArgb(24, 30, 48);
            flowMenu.FlowDirection = FlowDirection.TopDown;
            flowMenu.WrapContents = false;
            flowMenu.AutoScroll = false;
            flowMenu.Padding = new Padding(0);
            flowMenu.Controls.Add(btnPOS);
            flowMenu.Controls.Add(btnCategory);
            flowMenu.Controls.Add(btnProduct);
            flowMenu.Controls.Add(btnCustomer);
            flowMenu.Controls.Add(btnReports);
            flowMenu.Controls.Add(btnUserManage);

            ConfigureMenuButton(btnPOS, "btnPOS", "🛒 Bán hàng (POS)", btnPOS_Click);
            ConfigureMenuButton(btnCategory, "btnCategory", "📁 Quản lý Danh mục", btnCategory_Click);
            ConfigureMenuButton(btnProduct, "btnProduct", "📦 Quản lý Sản phẩm", btnProduct_Click);
            ConfigureMenuButton(btnCustomer, "btnCustomer", "👥 Quản lý Khách hàng", btnCustomer_Click);
            ConfigureMenuButton(btnReports, "btnReports", "📊 Báo cáo Doanh thu", btnReports_Click);
            ConfigureMenuButton(btnUserManage, "btnUserManage", "🛡 Quản trị Tài khoản", btnUserManage_Click);

            // Chân sidebar: nút Đăng xuất
            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Height = 60;
            panelUserFooter.Padding = new Padding(12, 10, 12, 10);
            panelUserFooter.BackColor = Color.FromArgb(24, 30, 48);
            panelUserFooter.Controls.Add(btnLogout);

            btnLogout.Name = "btnLogout";
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.Text = "🚪 Đăng xuất";
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.BackColor = Color.FromArgb(176, 58, 46);
            btnLogout.ForeColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // ===== Thanh tiêu đề trên (Breadcrumb & User Info) =====
            panelTopHeader.Name = "panelTopHeader";
            panelTopHeader.BackColor = Color.White;
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Size = new Size(1050, 60);
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Controls.Add(lblUserInfo);

            lblTitle.Name = "lblTitle";
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(24, 16);
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 30, 48);
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";

            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.AutoSize = false;
            lblUserInfo.Size = new Size(540, 60);
            lblUserInfo.Location = new Point(1050 - 540 - 16, 0);
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            lblUserInfo.Font = new Font("Segoe UI", 10F);
            lblUserInfo.ForeColor = Color.FromArgb(84, 110, 122);
            lblUserInfo.Text = "Xin chào: ...";

            // ===== Vùng nghiệp vụ trung tâm: nơi nhúng động các Form con =====
            panelMainContent.Name = "panelMainContent";
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            panelMainContent.Dock = DockStyle.Fill;

            // ===== Form =====
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            Size = new Size(1280, 720); // Độ phân giải HD chuẩn cho quầy thu ngân
            MinimumSize = new Size(1100, 700);
            Controls.Add(panelMainContent);   // Fill: z-order trên cùng => được dock sau cùng
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);       // Sidebar nằm dưới cùng => được dock trước, chiếm trọn chiều cao bên trái
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
            Load += FormMainShell_Load;
            panelSidebar.ResumeLayout(false);
            flowMenu.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            panelTopHeader.PerformLayout();
            ResumeLayout(false);
        }

        // Cấu hình giao diện chung cho một nút menu trên Sidebar
        private void ConfigureMenuButton(Button b, string name, string text, EventHandler onClick)
        {
            b.Name = name;
            b.Text = text;
            b.Size = new Size(230, 45);
            b.Margin = new Padding(0);
            b.Padding = new Padding(18, 0, 0, 0);
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 52, 80);
            b.BackColor = Color.FromArgb(24, 30, 48);
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 10.5F);
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
            b.Click += onClick;
        }

        private Panel panelSidebar;
        private Label lblLogo;
        private FlowLayoutPanel flowMenu;
        private Button btnPOS;
        private Button btnCategory;
        private Button btnProduct;
        private Button btnCustomer;
        private Button btnReports;
        private Button btnUserManage;
        private Panel panelUserFooter;
        private Button btnLogout;
        private Panel panelTopHeader;
        private Label lblTitle;
        private Label lblUserInfo;
        private Panel panelMainContent;
    }
}
