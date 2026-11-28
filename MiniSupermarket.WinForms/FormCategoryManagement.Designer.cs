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
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvCategories = new DataGridView();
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
            SuspendLayout();

            lblKeyword.AutoSize = true; lblKeyword.Location = new Point(12, 17); lblKeyword.Text = "Từ khóa:";
            txtKeyword.Location = new Point(80, 14); txtKeyword.Size = new Size(300, 23); txtKeyword.Name = "txtKeyword";
            btnSearch.Location = new Point(390, 12); btnSearch.Size = new Size(90, 28); btnSearch.Text = "Tìm kiếm"; btnSearch.Name = "btnSearch";
            btnSearch.Click += btnSearch_Click;
            btnLoad.Location = new Point(490, 12); btnLoad.Size = new Size(90, 28); btnLoad.Text = "Tải lại"; btnLoad.Name = "btnLoad";
            btnLoad.Click += btnLoad_Click;

            dgvCategories.Name = "dgvCategories";
            dgvCategories.Location = new Point(12, 50); dgvCategories.Size = new Size(776, 250);
            dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategories.ReadOnly = true;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.CellClick += dgvCategories_CellClick;

            lblId.AutoSize = true; lblId.Location = new Point(12, 322); lblId.Text = "Mã nhóm:";
            txtId.Name = "txtId"; txtId.Location = new Point(110, 319); txtId.Size = new Size(100, 23); txtId.ReadOnly = true;
            lblName.AutoSize = true; lblName.Location = new Point(12, 357); lblName.Text = "Tên nhóm:";
            txtCategoryName.Name = "txtCategoryName"; txtCategoryName.Location = new Point(110, 354); txtCategoryName.Size = new Size(300, 23);
            lblDesc.AutoSize = true; lblDesc.Location = new Point(12, 392); lblDesc.Text = "Mô tả:";
            txtDescription.Name = "txtDescription"; txtDescription.Location = new Point(110, 389); txtDescription.Size = new Size(300, 23);

            btnAdd.Name = "btnAdd"; btnAdd.Location = new Point(110, 430); btnAdd.Size = new Size(90, 30); btnAdd.Text = "Thêm"; btnAdd.Click += btnAdd_Click;
            btnUpdate.Name = "btnUpdate"; btnUpdate.Location = new Point(210, 430); btnUpdate.Size = new Size(90, 30); btnUpdate.Text = "Sửa"; btnUpdate.Click += btnUpdate_Click;
            btnDelete.Name = "btnDelete"; btnDelete.Location = new Point(310, 430); btnDelete.Size = new Size(90, 30); btnDelete.Text = "Xóa"; btnDelete.Click += btnDelete_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 480);
            Controls.Add(lblKeyword); Controls.Add(txtKeyword); Controls.Add(btnSearch); Controls.Add(btnLoad);
            Controls.Add(dgvCategories);
            Controls.Add(lblId); Controls.Add(txtId); Controls.Add(lblName); Controls.Add(txtCategoryName);
            Controls.Add(lblDesc); Controls.Add(txtDescription);
            Controls.Add(btnAdd); Controls.Add(btnUpdate); Controls.Add(btnDelete);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Nhóm hàng";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblKeyword;
        private TextBox txtKeyword;
        private Button btnSearch;
        private Button btnLoad;
        private DataGridView dgvCategories;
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
