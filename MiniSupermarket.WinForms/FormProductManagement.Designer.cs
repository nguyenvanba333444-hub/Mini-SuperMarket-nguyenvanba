namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlSearch = new Panel();
            lblSearch = new Label();
            txtSearchBarcode = new TextBox();
            lblFilter = new Label();
            cboFilterCategory = new ComboBox();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvProducts = new DataGridView();
            pnlDetail = new Panel();
            lblDetailTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblName = new Label();
            txtProductName = new TextBox();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblStock = new Label();
            nudStock = new NumericUpDown();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            pnlSearch.SuspendLayout();
            pnlDetail.SuspendLayout();
            SuspendLayout();

            // ===== Thanh tìm kiếm phía trên =====
            pnlSearch.BackColor = Color.White;
            pnlSearch.Location = new Point(16, 16);
            pnlSearch.Size = new Size(1018, 52);
            pnlSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearch.Controls.Add(lblSearch); pnlSearch.Controls.Add(txtSearchBarcode);
            pnlSearch.Controls.Add(lblFilter); pnlSearch.Controls.Add(cboFilterCategory);
            pnlSearch.Controls.Add(btnSearch); pnlSearch.Controls.Add(btnLoad);

            lblSearch.AutoSize = true; lblSearch.Location = new Point(14, 15); lblSearch.Text = "Mã vạch / Tên:";
            txtSearchBarcode.Name = "txtSearchBarcode"; txtSearchBarcode.Location = new Point(120, 12); txtSearchBarcode.Size = new Size(240, 27);
            txtSearchBarcode.BorderStyle = BorderStyle.FixedSingle;
            txtSearchBarcode.KeyDown += txtSearchBarcode_KeyDown;
            lblFilter.AutoSize = true; lblFilter.Location = new Point(380, 15); lblFilter.Text = "Nhóm hàng:";
            cboFilterCategory.Name = "cboFilterCategory"; cboFilterCategory.Location = new Point(465, 11); cboFilterCategory.Size = new Size(260, 28);
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            btnSearch.Name = "btnSearch"; btnSearch.Text = "Tìm kiếm"; btnSearch.Location = new Point(745, 9); btnSearch.Size = new Size(110, 34);
            btnSearch.Click += btnSearch_Click;
            btnLoad.Name = "btnLoad"; btnLoad.Text = "Tải lại"; btnLoad.Location = new Point(865, 9); btnLoad.Size = new Size(110, 34);
            btnLoad.Click += btnLoad_Click;

            // ===== Khu vực trung tâm (Trái): danh sách sản phẩm =====
            dgvProducts.Name = "dgvProducts";
            dgvProducts.Location = new Point(16, 80);
            dgvProducts.Size = new Size(672, 564);
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.CellClick += dgvProducts_CellClick;

            // ===== Khu vực chi tiết (Phải) =====
            pnlDetail.BackColor = Color.White;
            pnlDetail.Location = new Point(700, 80);
            pnlDetail.Size = new Size(334, 564);
            pnlDetail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlDetail.Controls.Add(lblDetailTitle);
            pnlDetail.Controls.Add(lblId); pnlDetail.Controls.Add(txtId);
            pnlDetail.Controls.Add(lblBarcode); pnlDetail.Controls.Add(txtBarcode);
            pnlDetail.Controls.Add(lblName); pnlDetail.Controls.Add(txtProductName);
            pnlDetail.Controls.Add(lblPrice); pnlDetail.Controls.Add(nudPrice);
            pnlDetail.Controls.Add(lblStock); pnlDetail.Controls.Add(nudStock);
            pnlDetail.Controls.Add(lblCategory); pnlDetail.Controls.Add(cboCategory);
            pnlDetail.Controls.Add(btnAdd); pnlDetail.Controls.Add(btnUpdate);
            pnlDetail.Controls.Add(btnDelete); pnlDetail.Controls.Add(btnClear);

            lblDetailTitle.AutoSize = true; lblDetailTitle.Location = new Point(14, 10);
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblDetailTitle.ForeColor = Color.FromArgb(0, 121, 107);
            lblDetailTitle.Text = "Thông tin sản phẩm";

            lblId.AutoSize = true; lblId.Location = new Point(16, 50); lblId.Text = "Mã SP:";
            txtId.Name = "txtId"; txtId.Location = new Point(16, 72); txtId.Size = new Size(302, 27);
            txtId.ReadOnly = true; txtId.BorderStyle = BorderStyle.FixedSingle; txtId.BackColor = Color.FromArgb(238, 238, 238);

            lblBarcode.AutoSize = true; lblBarcode.Location = new Point(16, 108); lblBarcode.Text = "Mã vạch:";
            txtBarcode.Name = "txtBarcode"; txtBarcode.Location = new Point(16, 130); txtBarcode.Size = new Size(302, 27);
            txtBarcode.BorderStyle = BorderStyle.FixedSingle;

            lblName.AutoSize = true; lblName.Location = new Point(16, 166); lblName.Text = "Tên sản phẩm:";
            txtProductName.Name = "txtProductName"; txtProductName.Location = new Point(16, 188); txtProductName.Size = new Size(302, 27);
            txtProductName.BorderStyle = BorderStyle.FixedSingle;

            lblPrice.AutoSize = true; lblPrice.Location = new Point(16, 224); lblPrice.Text = "Đơn giá (VNĐ):";
            nudPrice.Name = "nudPrice"; nudPrice.Location = new Point(16, 246); nudPrice.Size = new Size(302, 27);
            nudPrice.Minimum = 0; nudPrice.Maximum = 1000000000; nudPrice.Increment = 1000; nudPrice.ThousandsSeparator = true;

            lblStock.AutoSize = true; lblStock.Location = new Point(16, 282); lblStock.Text = "Tồn kho:";
            nudStock.Name = "nudStock"; nudStock.Location = new Point(16, 304); nudStock.Size = new Size(302, 27);
            nudStock.Minimum = 0; nudStock.Maximum = 1000000; nudStock.ThousandsSeparator = true;

            lblCategory.AutoSize = true; lblCategory.Location = new Point(16, 340); lblCategory.Text = "Nhóm hàng:";
            cboCategory.Name = "cboCategory"; cboCategory.Location = new Point(16, 362); cboCategory.Size = new Size(302, 28);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            btnAdd.Name = "btnAdd"; btnAdd.Text = "Thêm mới"; btnAdd.Location = new Point(16, 414); btnAdd.Size = new Size(146, 40); btnAdd.Click += btnAdd_Click;
            btnUpdate.Name = "btnUpdate"; btnUpdate.Text = "Cập nhật"; btnUpdate.Location = new Point(172, 414); btnUpdate.Size = new Size(146, 40); btnUpdate.Click += btnUpdate_Click;
            btnDelete.Name = "btnDelete"; btnDelete.Text = "Xóa"; btnDelete.Location = new Point(16, 464); btnDelete.Size = new Size(146, 40); btnDelete.Click += btnDelete_Click;
            btnClear.Name = "btnClear"; btnClear.Text = "Nhập mới"; btnClear.Location = new Point(172, 464); btnClear.Size = new Size(146, 40); btnClear.Click += btnClear_Click;

            // ===== Form =====
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(244, 245, 247);
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1050, 660);
            Controls.Add(pnlSearch); Controls.Add(dgvProducts); Controls.Add(pnlDetail);
            Name = "FormProductManagement";
            Text = "Quản lý Sản phẩm";
            Load += FormProductManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            pnlSearch.ResumeLayout(false); pnlSearch.PerformLayout();
            pnlDetail.ResumeLayout(false); pnlDetail.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlSearch;
        private Label lblSearch;
        private TextBox txtSearchBarcode;
        private Label lblFilter;
        private ComboBox cboFilterCategory;
        private Button btnSearch;
        private Button btnLoad;
        private DataGridView dgvProducts;
        private Panel pnlDetail;
        private Label lblDetailTitle;
        private Label lblId;
        private TextBox txtId;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Label lblName;
        private TextBox txtProductName;
        private Label lblPrice;
        private NumericUpDown nudPrice;
        private Label lblStock;
        private NumericUpDown nudStock;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
    }
}
