namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlFilter = new Panel();
            lblDate = new Label();
            dtpReportDate = new DateTimePicker();
            btnRunReport = new Button();
            tblKpi = new TableLayoutPanel();
            pnlOrders = new Panel();
            lblOrdersCaption = new Label();
            lblTotalOrders = new Label();
            pnlRevenue = new Panel();
            lblRevenueCaption = new Label();
            lblTotalRevenue = new Label();
            pnlBest = new Panel();
            lblBestCaption = new Label();
            lblBestSeller = new Label();
            lblNote = new Label();
            pnlFilter.SuspendLayout();
            tblKpi.SuspendLayout();
            pnlOrders.SuspendLayout();
            pnlRevenue.SuspendLayout();
            pnlBest.SuspendLayout();
            SuspendLayout();

            // ===== Thanh chọn ngày =====
            pnlFilter.BackColor = Color.White;
            pnlFilter.Location = new Point(16, 16);
            pnlFilter.Size = new Size(1018, 56);
            pnlFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFilter.Controls.Add(lblDate); pnlFilter.Controls.Add(dtpReportDate); pnlFilter.Controls.Add(btnRunReport);

            lblDate.AutoSize = true; lblDate.Location = new Point(16, 17); lblDate.Text = "Ngày báo cáo:";
            dtpReportDate.Name = "dtpReportDate"; dtpReportDate.Location = new Point(125, 13); dtpReportDate.Size = new Size(200, 27);
            dtpReportDate.Format = DateTimePickerFormat.Short;
            btnRunReport.Name = "btnRunReport"; btnRunReport.Text = "Xem báo cáo";
            btnRunReport.Location = new Point(345, 10); btnRunReport.Size = new Size(140, 36); btnRunReport.Click += btnRunReport_Click;

            // ===== 3 thẻ KPI =====
            tblKpi.Name = "tblKpi";
            tblKpi.Location = new Point(16, 90);
            tblKpi.Size = new Size(1018, 170);
            tblKpi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tblKpi.ColumnCount = 3;
            tblKpi.RowCount = 1;
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tblKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblKpi.Controls.Add(pnlOrders, 0, 0);
            tblKpi.Controls.Add(pnlRevenue, 1, 0);
            tblKpi.Controls.Add(pnlBest, 2, 0);

            // Thẻ 1: Tổng số hóa đơn (xanh dương)
            pnlOrders.BackColor = Color.FromArgb(21, 101, 192);
            pnlOrders.Dock = DockStyle.Fill; pnlOrders.Margin = new Padding(0, 0, 8, 0); pnlOrders.Size = new Size(331, 170);
            pnlOrders.Controls.Add(lblOrdersCaption); pnlOrders.Controls.Add(lblTotalOrders);
            ConfigureKpiCaption(lblOrdersCaption, "TỔNG SỐ HÓA ĐƠN");
            ConfigureKpiValue(lblTotalOrders, "lblTotalOrders", "0");

            // Thẻ 2: Tổng doanh thu (xanh lá)
            pnlRevenue.BackColor = Color.FromArgb(46, 125, 50);
            pnlRevenue.Dock = DockStyle.Fill; pnlRevenue.Margin = new Padding(4, 0, 4, 0); pnlRevenue.Size = new Size(331, 170);
            pnlRevenue.Controls.Add(lblRevenueCaption); pnlRevenue.Controls.Add(lblTotalRevenue);
            ConfigureKpiCaption(lblRevenueCaption, "TỔNG DOANH THU");
            ConfigureKpiValue(lblTotalRevenue, "lblTotalRevenue", "0 đ");

            // Thẻ 3: Mặt hàng bán chạy nhất (cam)
            pnlBest.BackColor = Color.FromArgb(239, 108, 0);
            pnlBest.Dock = DockStyle.Fill; pnlBest.Margin = new Padding(8, 0, 0, 0); pnlBest.Size = new Size(331, 170);
            pnlBest.Controls.Add(lblBestCaption); pnlBest.Controls.Add(lblBestSeller);
            ConfigureKpiCaption(lblBestCaption, "MẶT HÀNG BÁN CHẠY NHẤT");
            ConfigureKpiValue(lblBestSeller, "lblBestSeller", "—");
            lblBestSeller.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBestSeller.AutoEllipsis = true;

            lblNote.Name = "lblNote";
            lblNote.AutoSize = true; lblNote.Location = new Point(18, 280);
            lblNote.ForeColor = Color.FromArgb(84, 110, 122);
            lblNote.Text = "Chọn ngày rồi bấm \"Xem báo cáo\". Chỉ tài khoản Admin được xem dữ liệu tài chính.";

            // ===== Form =====
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(244, 245, 247);
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1050, 660);
            Controls.Add(pnlFilter); Controls.Add(tblKpi); Controls.Add(lblNote);
            Name = "FormQuickReport";
            Text = "Báo cáo Doanh thu";
            Load += FormQuickReport_Load;
            pnlFilter.ResumeLayout(false); pnlFilter.PerformLayout();
            pnlOrders.ResumeLayout(false);
            pnlRevenue.ResumeLayout(false);
            pnlBest.ResumeLayout(false);
            tblKpi.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        // Nhãn tiêu đề của thẻ KPI
        private static void ConfigureKpiCaption(Label l, string text)
        {
            l.AutoSize = true;
            l.Location = new Point(18, 18);
            l.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            l.ForeColor = Color.White;
            l.Text = text;
        }

        // Nhãn giá trị lớn của thẻ KPI
        private static void ConfigureKpiValue(Label l, string name, string text)
        {
            l.Name = name;
            l.AutoSize = false;
            l.Location = new Point(18, 60);
            l.Size = new Size(295, 90);
            l.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            l.TextAlign = ContentAlignment.MiddleLeft;
            l.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            l.ForeColor = Color.White;
            l.Text = text;
        }

        private Panel pnlFilter;
        private Label lblDate;
        private DateTimePicker dtpReportDate;
        private Button btnRunReport;
        private TableLayoutPanel tblKpi;
        private Panel pnlOrders;
        private Label lblOrdersCaption;
        private Label lblTotalOrders;
        private Panel pnlRevenue;
        private Label lblRevenueCaption;
        private Label lblTotalRevenue;
        private Panel pnlBest;
        private Label lblBestCaption;
        private Label lblBestSeller;
        private Label lblNote;
    }
}
