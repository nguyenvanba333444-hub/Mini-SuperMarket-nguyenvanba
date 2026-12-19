using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    // Báo cáo Doanh thu nhanh theo ngày (CHỈ Admin)
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
            Theme.StyleButton(btnRunReport, Theme.Primary);
            dtpReportDate.Value = DateTime.Today;
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            // Lớp bảo vệ thứ 2 ngay trong Form: dù ai đó mở nhầm Form này, vai trò khác Admin vẫn bị chặn
            if (!SessionManager.IsInRole("Admin"))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                btnRunReport.Enabled = false;
                return;
            }

            await RunReportAsync(); // Mặc định hiển thị báo cáo hôm nay
        }

        private async void btnRunReport_Click(object? sender, EventArgs e)
        {
            await RunReportAsync();
        }

        // GET /api/orders/quick-report?date=yyyy-MM-dd
        private async Task RunReportAsync()
        {
            btnRunReport.Enabled = false;
            try
            {
                string date = dtpReportDate.Value.ToString("yyyy-MM-dd");
                var response = await ApiClientService.Client.GetAsync($"orders/quick-report?date={date}");

                if (!response.IsSuccessStatusCode)
                {
                    string msg = await ApiClientService.ReadErrorMessageAsync(response, "Không lấy được dữ liệu báo cáo!");
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var report = await response.Content.ReadFromJsonAsync<DailyReportDto>();
                if (report == null) return;

                lblTotalOrders.Text = report.TotalOrders.ToString("N0");
                lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                lblBestSeller.Text = string.IsNullOrEmpty(report.BestSeller)
                    ? "Chưa có giao dịch"
                    : $"{report.BestSeller} (x{report.BestSellerQuantity})";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (SessionManager.IsInRole("Admin")) btnRunReport.Enabled = true;
            }
        }
    }
}
