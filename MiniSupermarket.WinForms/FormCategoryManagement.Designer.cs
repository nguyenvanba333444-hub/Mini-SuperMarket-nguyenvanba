namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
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
            dgvCategories = new DataGridView();
            pnlDetail = new Panel();
            lblDetailTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblName = new Label();
            txtCategoryName = new TextBox();
            lblDesc = new Label();
            txtDescription = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            pnlHeader.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlDetail.SuspendLayout();
            SuspendLayout();

            // Header
            pnlHeader.Name = "pnlHeader";
            pnlHeader.BackColor = Color.FromArgb(0, 121, 107);
            pnlHeader.Location = new Point(0, 0); pnlHeader.Size = new Size(920, 70);
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.Controls.Add(lblTitle); pnlHeader.Controls.Add(lblSubtitle);
            lblTitle.AutoSize = true; lblTitle.Location = new Point(24, 8);
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold); lblTitle.ForeColor = Color.White;
            lblTitle.Text = "QUẢN LÝ NHÓM HÀNG";
            lblSubtitle.AutoSize = true; lblSubtitle.Location = new Point(26, 42);
            lblSubtitle.Font = new Font("Segoe UI", 9.5F); lblSubtitle.ForeColor = Color.FromArgb(178, 223, 219);
            lblSubtitle.Text = "Mini SuperMarket";

            // Thanh tìm kiếm
            pnlSearch.BackColor = Color.White;
            pnlSearch.Location = new Point(24, 90); pnlSearch.Size = new Size(872, 50);
            pnlSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearch.Controls.Add(lblKeyword); pnlSearch.Controls.Add(txtKeyword);
            pnlSearch.Controls.Add(btnSearch); pnlSearch.Controls.Add(btnLoad);
            lblKeyword.AutoSize = true; lblKeyword.Location = new Point(14, 14); lblKeyword.Text = "Từ khóa:";
            txtKeyword.Name = "txtKeyword"; txtKeyword.Location = new Point(90, 11); txtKeyword.Size = new Size(380, 27);
            txtKeyword.BorderStyle = BorderStyle.FixedSingle;
            btnSearch.Name = "btnSearch"; btnSearch.Text = "Tìm kiếm"; btnSearch.Location = new Point(485, 8); btnSearch.Size = new Size(110, 34);
            btnSearch.Click += btnSearch_Click;
            btnLoad.Name = "btnLoad"; btnLoad.Text = "Tải lại"; btnLoad.Location = new Point(605, 8); btnLoad.Size = new Size(110, 34);
            btnLoad.Click += btnLoad_Click;

            // Bảng dữ liệu
            dgvCategories.Name = "dgvCategories";
            dgvCategories.Location = new Point(24, 152); dgvCategories.Size = new Size(872, 270);
            dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategories.ReadOnly = true;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.CellClick += dgvCategories_CellClick;

            // Khung thông tin chi tiết
            pnlDetail.BackColor = Color.White;
            pnlDetail.Location = new Point(24, 436); pnlDetail.Size = new Size(872, 164);
            pnlDetail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDetail.Controls.Add(lblDetailTitle);
            pnlDetail.Controls.Add(lblId); pnlDetail.Controls.Add(txtId);
            pnlDetail.Controls.Add(lblName); pnlDetail.Controls.Add(txtCategoryName);
            pnlDetail.Controls.Add(lblDesc); pnlDetail.Controls.Add(txtDescription);
            pnlDetail.Controls.Add(btnAdd); pnlDetail.Controls.Add(btnUpdate); pnlDetail.Controls.Add(btnDelete);

            lblDetailTitle.AutoSize = true; lblDetailTitle.Location = new Point(14, 8);
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblDetailTitle.ForeColor = Color.FromArgb(0, 121, 107);
            lblDetailTitle.Text = "Thông tin nhóm hàng";

            lblId.AutoSize = true; lblId.Location = new Point(16, 46); lblId.Text = "Mã nhóm:";
            txtId.Name = "txtId"; txtId.Location = new Point(120, 43); txtId.Size = new Size(120, 27);
            txtId.ReadOnly = true; txtId.BorderStyle = BorderStyle.FixedSingle; txtId.BackColor = Color.FromArgb(238, 238, 238);

            lblName.AutoSize = true; lblName.Location = new Point(16, 82); lblName.Text = "Tên nhóm:";
            txtCategoryName.Name = "txtCategoryName"; txtCategoryName.Location = new Point(120, 79); txtCategoryName.Size = new Size(340, 27);
            txtCategoryName.BorderStyle = BorderStyle.FixedSingle;

            lblDesc.AutoSize = true; lblDesc.Location = new Point(16, 118); lblDesc.Text = "Mô tả:";
            txtDescription.Name = "txtDescription"; txtDescription.Location = new Point(120, 115); txtDescription.Size = new Size(340, 27);
            txtDescription.BorderStyle = BorderStyle.FixedSingle;

            btnAdd.Name = "btnAdd"; btnAdd.Text = "Thêm"; btnAdd.Location = new Point(500, 78); btnAdd.Size = new Size(110, 40); btnAdd.Click += btnAdd_Click;
            btnUpdate.Name = "btnUpdate"; btnUpdate.Text = "Sửa"; btnUpdate.Location = new Point(620, 78); btnUpdate.Size = new Size(110, 40); btnUpdate.Click += btnUpdate_Click;
            btnDelete.Name = "btnDelete"; btnDelete.Text = "Xóa"; btnDelete.Location = new Point(740, 78); btnDelete.Size = new Size(110, 40); btnDelete.Click += btnDelete_Click;

            // Form
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(244, 246, 248);
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(920, 624);
            MinimumSize = new Size(936, 663);
            Controls.Add(pnlHeader); Controls.Add(pnlSearch); Controls.Add(dgvCategories); Controls.Add(pnlDetail);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Nhóm hàng";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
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
        private DataGridView dgvCategories;
        private Panel pnlDetail;
        private Label lblDetailTitle;
        private Label lblId;
        private TextBox txtId;
        private Label lblName;
        private TextBox txtCategoryName;
        private Label lblDesc;
        private TextBox txtDescription;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
    }
}
