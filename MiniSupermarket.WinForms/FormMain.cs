namespace MiniSupermarket.WinForms
{
    // Form menu chính: chọn phân hệ cần quản lý
    public class FormMain : Form
    {
        public FormMain()
        {
            Text = "Mini SuperMarket - Menu chính";
            ClientSize = new Size(600, 400);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;
            Font = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // Thanh tiêu đề
            var header = new Panel { Location = new Point(0, 0), Size = new Size(600, 90), BackColor = Theme.Primary };
            header.Controls.Add(new Label
            {
                Text = "MINI SUPERMARKET",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(24, 14)
            });
            header.Controls.Add(new Label
            {
                Text = $"Xin chào! Bạn đang đăng nhập với quyền: {SessionManager.CurrentRole}",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Theme.PrimaryLight,
                AutoSize = true,
                Location = new Point(27, 54)
            });
            // Nút Đăng xuất ở góc phải thanh tiêu đề
            var btnLogout = new Button
            {
                Text = "Đăng xuất",
                Location = new Point(460, 28),
                Size = new Size(120, 36),
                BackColor = Color.White,
                ForeColor = Theme.PrimaryDark,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Theme.PrimaryLight;
            btnLogout.Click += BtnLogout_Click;
            header.Controls.Add(btnLogout);
            Controls.Add(header);

            // Hai thẻ chức năng
            var btnCategory = CreateCard("Quản lý Nhóm hàng", "Xem, thêm, sửa, xóa\nvà tìm kiếm nhóm hàng", new Point(40, 130));
            var btnCustomer = CreateCard("Quản lý Khách hàng", "Khách hàng thân thiết,\nđiểm tích lũy, hạng thẻ", new Point(320, 130));

            btnCategory.Click += (s, e) => new FormCategoryManagement().Show();
            btnCustomer.Click += (s, e) => new FormCustomerManagement().Show();

            Controls.Add(btnCategory);
            Controls.Add(btnCustomer);

            Controls.Add(new Label
            {
                Text = "Chọn một phân hệ để bắt đầu làm việc",
                ForeColor = Theme.Gray,
                AutoSize = true,
                Location = new Point(40, 340)
            });
        }

        // Đăng xuất: xóa Token, đóng các form con và quay lại màn hình đăng nhập
        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            // Xóa phiên làm việc
            SessionManager.JwtToken = string.Empty;
            SessionManager.CurrentRole = string.Empty;

            // Đóng các form quản lý đang mở
            foreach (var form in Application.OpenForms.Cast<Form>().ToList())
            {
                if (form is FormCategoryManagement || form is FormCustomerManagement)
                {
                    form.Close();
                }
            }

            // Báo cho FormLogin biết là người dùng đăng xuất (không phải thoát ứng dụng)
            DialogResult = DialogResult.Retry;
            Close();
        }

        private static Button CreateCard(string title, string description, Point location)
        {
            var b = new Button
            {
                Text = title + "\n\n" + description,
                Location = location,
                Size = new Size(240, 170),
                BackColor = Color.White,
                ForeColor = Theme.PrimaryDark,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderColor = Theme.Primary;
            b.FlatAppearance.BorderSize = 2;
            b.FlatAppearance.MouseOverBackColor = Theme.PrimaryLight;
            return b;
        }
    }
}
