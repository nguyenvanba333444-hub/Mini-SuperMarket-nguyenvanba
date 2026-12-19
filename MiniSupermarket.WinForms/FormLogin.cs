namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            Theme.StyleButton(btnLogin, Theme.Primary);
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            // Kiểm tra ràng buộc cơ bản phía Client
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                // Gọi POST /api/auth/login; thành công thì Token, Username, Role đã nằm trong SessionManager
                var (success, message) = await ApiClientService.LoginAsync(username, password);

                if (!success)
                {
                    MessageBox.Show(message, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Mở khung điều khiển trung tâm (Shell); Shell tự thích ứng giao diện theo vai trò
                var shell = new FormMainShell();
                this.Hide();
                var result = shell.ShowDialog();

                if (result == DialogResult.Retry)
                {
                    // Người dùng bấm Đăng xuất: hiện lại màn hình đăng nhập
                    txtUser.Clear();
                    txtPass.Clear();
                    this.Show();
                    txtUser.Focus();
                }
                else
                {
                    this.Close(); // Đóng hẳn ứng dụng khi cửa sổ chính bị tắt
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}
