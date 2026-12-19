using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    // Quản trị Tài khoản & Phân quyền (dành riêng cho: Admin)
    public partial class FormUserManagement : Form
    {
        public FormUserManagement()
        {
            InitializeComponent();
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;

            Theme.StyleGrid(dgvUsers);
            Theme.StyleButton(btnAddUser, Theme.Success);
            Theme.StyleButton(btnResetPassword, Theme.Warning);
            Theme.StyleButton(btnToggleLock, Theme.Danger);

            dgvUsers.DataBindingComplete += (s, e) =>
            {
                Theme.SetHeaders(dgvUsers,
                    ("Id", "Mã", 8f), ("Username", "Tên đăng nhập", 24f), ("FullName", "Họ và tên", 30f),
                    ("Role", "Vai trò", 18f), ("IsActive", "Hoạt động", 12f));

                // Tài khoản bị khóa hiển thị chữ xám để dễ nhận biết
                foreach (DataGridViewRow row in dgvUsers.Rows)
                {
                    if (row.DataBoundItem is UserDto u && !u.IsActive)
                    {
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                    }
                }
            };
        }

        private async void FormUserManagement_Load(object? sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        private UserDto? GetSelectedUser() => dgvUsers.CurrentRow?.DataBoundItem as UserDto;

        // GET /api/users (chỉ Admin); giữ lại dòng đang chọn sau khi tải lại
        private async Task LoadUsersAsync(int? reselectId = null)
        {
            try
            {
                var users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
                dgvUsers.DataSource = users;

                if (reselectId.HasValue)
                {
                    foreach (DataGridViewRow row in dgvUsers.Rows)
                    {
                        if (row.DataBoundItem is UserDto u && u.Id == reselectId.Value)
                        {
                            dgvUsers.CurrentCell = row.Cells[0];
                            row.Selected = true;
                            break;
                        }
                    }
                }
                UpdateSelectedInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateSelectedInfo();
        }

        // Cập nhật dòng thông tin "Đang chọn" và chữ trên nút Khóa/Mở khóa
        private void UpdateSelectedInfo()
        {
            var user = GetSelectedUser();
            if (user == null)
            {
                lblSelected.Text = "Chọn một nhân viên trong danh sách để đặt lại mật khẩu hoặc khóa / mở khóa.";
                btnToggleLock.Text = "Khóa / Mở khóa";
                return;
            }

            lblSelected.Text = $"Đang chọn: {user.FullName} ({user.Username})\nVai trò: {user.Role} - {(user.IsActive ? "Đang hoạt động" : "Đã bị khóa")}";
            btnToggleLock.Text = user.IsActive ? "Khóa tài khoản" : "Mở khóa tài khoản";
        }

        // ================== TẠO TÀI KHOẢN ==================

        private async void btnAddUser_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Họ và tên không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtPassword.Text.Trim().Length < 6)
            {
                MessageBox.Show("Mật khẩu phải từ 6 ký tự trở lên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
            };

            var res = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
                txtUsername.Clear();
                txtPassword.Clear();
                txtFullName.Clear();
            }
            else
            {
                string msg = await ApiClientService.ReadErrorMessageAsync(res, "Tạo tài khoản thất bại!");
                MessageBox.Show(msg, "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ================== ĐẶT LẠI MẬT KHẨU ==================

        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            var user = GetSelectedUser();
            if (user == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần đặt lại mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newPass = txtPassword.Text.Trim();
            if (newPass != string.Empty && newPass.Length < 6)
            {
                MessageBox.Show("Mật khẩu mới phải từ 6 ký tự trở lên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string question = newPass == string.Empty
                ? $"Đặt lại mật khẩu của '{user.Username}' về mặc định (123456)?"
                : $"Đặt mật khẩu mới (đã nhập ở ô Mật khẩu) cho '{user.Username}'?";
            if (MessageBox.Show(question, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var res = await ApiClientService.Client.PutAsJsonAsync($"users/{user.Id}/reset-password", new { NewPassword = newPass == string.Empty ? null : newPass });
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Đã đặt lại mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPassword.Clear();
            }
            else
            {
                string msg = await ApiClientService.ReadErrorMessageAsync(res, "Đặt lại mật khẩu thất bại!");
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ================== KHÓA / MỞ KHÓA ==================

        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            var user = GetSelectedUser();
            if (user == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần khóa / mở khóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.Equals(user.Username, SessionManager.CurrentUsername, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không thể tự khóa tài khoản đang đăng nhập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string action = user.IsActive ? "KHÓA" : "MỞ KHÓA";
            if (MessageBox.Show($"Xác nhận {action} tài khoản '{user.Username}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var res = await ApiClientService.Client.PutAsync($"users/{user.Id}/toggle-lock", null);
            if (res.IsSuccessStatusCode)
            {
                await LoadUsersAsync(user.Id);
            }
            else
            {
                string msg = await ApiClientService.ReadErrorMessageAsync(res, "Thao tác thất bại!");
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
