namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tblRoot = new TableLayoutPanel();
            pnlLeft = new Panel();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            dgvCart = new DataGridView();
            btnRemoveItem = new Button();
            lblCartHint = new Label();
            pnlRight = new Panel();
            lblCustomerTitle = new Label();
            lblPhone = new Label();
            txtCustomerPhone = new TextBox();
            lblCustomerName = new Label();
            lblTotalCaption = new Label();
            lblTotalAmount = new Label();
            lblCashCaption = new Label();
            txtCashReceived = new TextBox();
            lblChangeCaption = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            tblRoot.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            SuspendLayout();

            // Bố cục 2 cột: Trái 65% (giỏ hàng) - Phải 35% (khách hàng & thanh toán)
            tblRoot.Name = "tblRoot";
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.Padding = new Padding(16);
            tblRoot.ColumnCount = 2;
            tblRoot.RowCount = 1;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.Controls.Add(pnlLeft, 0, 0);
            tblRoot.Controls.Add(pnlRight, 1, 0);

            // ===== Khu vực TRÁI: giỏ hàng =====
            pnlLeft.Name = "pnlLeft";
            pnlLeft.BackColor = Color.White;
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Margin = new Padding(0, 0, 8, 0);
            pnlLeft.Size = new Size(654, 628);
            pnlLeft.Controls.Add(lblBarcode);
            pnlLeft.Controls.Add(txtBarcode);
            pnlLeft.Controls.Add(dgvCart);
            pnlLeft.Controls.Add(btnRemoveItem);
            pnlLeft.Controls.Add(lblCartHint);

            lblBarcode.AutoSize = true;
            lblBarcode.Location = new Point(14, 12);
            lblBarcode.ForeColor = Color.FromArgb(0, 121, 107);
            lblBarcode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBarcode.Text = "Quét mã vạch (hoặc nhập mã rồi nhấn Enter):";

            txtBarcode.Name = "txtBarcode";
            txtBarcode.Location = new Point(14, 38);
            txtBarcode.Size = new Size(626, 34);
            txtBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBarcode.Font = new Font("Segoe UI", 14F);
            txtBarcode.BorderStyle = BorderStyle.FixedSingle;
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            dgvCart.Name = "dgvCart";
            dgvCart.Location = new Point(14, 86);
            dgvCart.Size = new Size(626, 480);
            dgvCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.CellEndEdit += dgvCart_CellEndEdit;
            dgvCart.DataError += dgvCart_DataError;

            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Text = "Xóa dòng đã chọn";
            btnRemoveItem.Location = new Point(14, 576);
            btnRemoveItem.Size = new Size(180, 38);
            btnRemoveItem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRemoveItem.Click += btnRemoveItem_Click;

            lblCartHint.AutoSize = true;
            lblCartHint.Location = new Point(206, 586);
            lblCartHint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCartHint.ForeColor = Color.Gray;
            lblCartHint.Font = new Font("Segoe UI", 9F);
            lblCartHint.Text = "Mẹo: bấm đúp vào ô SL để sửa số lượng";

            // ===== Khu vực PHẢI: khách hàng & thanh toán =====
            pnlRight.Name = "pnlRight";
            pnlRight.BackColor = Color.White;
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Margin = new Padding(8, 0, 0, 0);
            pnlRight.Size = new Size(348, 628);
            pnlRight.Controls.Add(lblCustomerTitle);
            pnlRight.Controls.Add(lblPhone);
            pnlRight.Controls.Add(txtCustomerPhone);
            pnlRight.Controls.Add(lblCustomerName);
            pnlRight.Controls.Add(lblTotalCaption);
            pnlRight.Controls.Add(lblTotalAmount);
            pnlRight.Controls.Add(lblCashCaption);
            pnlRight.Controls.Add(txtCashReceived);
            pnlRight.Controls.Add(lblChangeCaption);
            pnlRight.Controls.Add(lblChange);
            pnlRight.Controls.Add(btnCheckout);
            pnlRight.Controls.Add(btnClearCart);

            lblCustomerTitle.AutoSize = true;
            lblCustomerTitle.Location = new Point(16, 12);
            lblCustomerTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCustomerTitle.ForeColor = Color.FromArgb(0, 121, 107);
            lblCustomerTitle.Text = "Khách hàng thân thiết";

            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(16, 46);
            lblPhone.Text = "Số điện thoại (Enter để tra cứu):";

            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.Location = new Point(16, 70);
            txtCustomerPhone.Size = new Size(316, 30);
            txtCustomerPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCustomerPhone.Font = new Font("Segoe UI", 11F);
            txtCustomerPhone.BorderStyle = BorderStyle.FixedSingle;
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
            txtCustomerPhone.Leave += txtCustomerPhone_Leave;

            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.AutoSize = false;
            lblCustomerName.Location = new Point(16, 106);
            lblCustomerName.Size = new Size(316, 44);
            lblCustomerName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCustomerName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCustomerName.ForeColor = Color.Gray;
            lblCustomerName.Text = "Khách vãng lai";

            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Location = new Point(16, 164);
            lblTotalCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalCaption.Text = "TỔNG TIỀN CẦN THANH TOÁN";

            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.AutoSize = false;
            lblTotalAmount.Location = new Point(16, 188);
            lblTotalAmount.Size = new Size(316, 56);
            lblTotalAmount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            lblTotalAmount.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(198, 40, 40);
            lblTotalAmount.Text = "0 đ";

            lblCashCaption.AutoSize = true;
            lblCashCaption.Location = new Point(16, 262);
            lblCashCaption.Text = "Tiền khách đưa:";

            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.Location = new Point(16, 286);
            txtCashReceived.Size = new Size(316, 34);
            txtCashReceived.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCashReceived.Font = new Font("Segoe UI", 14F);
            txtCashReceived.TextAlign = HorizontalAlignment.Right;
            txtCashReceived.BorderStyle = BorderStyle.FixedSingle;
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            lblChangeCaption.AutoSize = true;
            lblChangeCaption.Location = new Point(16, 334);
            lblChangeCaption.Text = "Tiền thừa trả lại khách:";

            lblChange.Name = "lblChange";
            lblChange.AutoSize = false;
            lblChange.Location = new Point(16, 358);
            lblChange.Size = new Size(316, 40);
            lblChange.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblChange.TextAlign = ContentAlignment.MiddleRight;
            lblChange.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblChange.Text = "0 đ";

            btnCheckout.Name = "btnCheckout";
            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.Location = new Point(16, 498);
            btnCheckout.Size = new Size(316, 60);
            btnCheckout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.Name = "btnClearCart";
            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.Location = new Point(16, 568);
            btnClearCart.Size = new Size(316, 44);
            btnClearCart.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnClearCart.Click += btnClearCart_Click;

            // ===== Form =====
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(244, 245, 247);
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1050, 660);
            Controls.Add(tblRoot);
            Name = "FormPOS";
            Text = "Bán hàng (POS)";
            Load += FormPOS_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            tblRoot.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ResumeLayout(false);
        }

        private TableLayoutPanel tblRoot;
        private Panel pnlLeft;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private DataGridView dgvCart;
        private Button btnRemoveItem;
        private Label lblCartHint;
        private Panel pnlRight;
        private Label lblCustomerTitle;
        private Label lblPhone;
        private TextBox txtCustomerPhone;
        private Label lblCustomerName;
        private Label lblTotalCaption;
        private Label lblTotalAmount;
        private Label lblCashCaption;
        private TextBox txtCashReceived;
        private Label lblChangeCaption;
        private Label lblChange;
        private Button btnCheckout;
        private Button btnClearCart;
    }
}
