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
