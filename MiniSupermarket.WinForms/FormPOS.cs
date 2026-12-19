using System.ComponentModel;
using System.Globalization;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    // Màn hình Bán hàng quầy POS (dành cho: Cashier, Admin)
    public partial class FormPOS : Form
    {
        // BindingList giúp DataGridView tự cập nhật khi thêm/xóa dòng trong giỏ hàng
        private readonly BindingList<CartItemDto> _cart = new();

        private string _memberPhone = string.Empty;  // SĐT đã được xác thực là khách thân thiết
        private string _lastLookupPhone = string.Empty;

        public FormPOS()
        {
            InitializeComponent();
            SetupCartGrid();

            Theme.StyleButton(btnCheckout, Color.FromArgb(27, 94, 32));   // Xanh lá đậm
            Theme.StyleButton(btnClearCart, Theme.Danger);                // Đỏ
            Theme.StyleButton(btnRemoveItem, Theme.Gray);
            btnCheckout.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        }

        private void FormPOS_Load(object? sender, EventArgs e)
        {
            // Đưa con trỏ vào ô quét mã vạch để thu ngân quét hàng ngay
            BeginInvoke(new Action(() => txtBarcode.Focus()));
        }

        // Phím tắt F9 = Thanh toán
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9)
            {
                btnCheckout.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void SetupCartGrid()
        {
            Theme.StyleGrid(dgvCart);
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 80, ReadOnly = true });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, ReadOnly = true });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice", HeaderText = "Đơn Giá", Width = 110, ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            // Cột SL cho phép sửa trực tiếp
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity", HeaderText = "SL", Width = 70,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalPrice", HeaderText = "Thành Tiền", Width = 120, ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvCart.DataSource = _cart;
        }

        // ================== GIỎ HÀNG ==================

        // Bắt sự kiện quét mã Barcode (nhấn Enter)
        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                e.SuppressKeyPress = true; // Tránh tiếng "bíp" của Windows khi nhấn Enter
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
                txtBarcode.Focus();
            }
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                // Gọi API tra cứu sản phẩm theo Barcode: GET /api/products/barcode/{barcode}
                var response = await ApiClientService.Client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!response.IsSuccessStatusCode)
                {
                    string msg = await ApiClientService.ReadErrorMessageAsync(response, "Không tra cứu được sản phẩm từ máy chủ!");
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (product.StockQuantity <= 0)
                {
                    MessageBox.Show($"Sản phẩm '{product.ProductName}' đã hết hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                if (existingItem != null)
                {
                    if (existingItem.Quantity + 1 > product.StockQuantity)
                    {
                        MessageBox.Show($"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    existingItem.Quantity++;
                    existingItem.StockQuantity = product.StockQuantity;
                }
                else
                {
                    _cart.Add(new CartItemDto
                    {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        UnitPrice = product.Price,
                        StockQuantity = product.StockQuantity,
                        Quantity = 1
                    });
                }
                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Vẽ lại giỏ hàng + tổng tiền + tiền thừa
        private void UpdateCartDisplay()
        {
            _cart.ResetBindings(); // Làm mới các cột tính toán (Thành tiền)
            decimal total = _cart.Sum(x => x.TotalPrice);
            lblTotalAmount.Text = $"{total:N0} đ";
            CalculateChange();
        }

        // Sửa số lượng trực tiếp trên lưới: kiểm tra 1 <= SL <= tồn kho
        private void dgvCart_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _cart.Count) return;
            var item = _cart[e.RowIndex];

            if (item.Quantity < 1)
            {
                item.Quantity = 1;
            }
            else if (item.Quantity > item.StockQuantity)
            {
                MessageBox.Show($"Sản phẩm '{item.ProductName}' chỉ còn {item.StockQuantity} trong kho!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                item.Quantity = item.StockQuantity;
            }

            // Hoãn việc làm mới lưới ra khỏi sự kiện sửa ô để tránh lỗi "reentrant call"
            BeginInvoke(new Action(UpdateCartDisplay));
        }

        private void dgvCart_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show("Số lượng phải là số nguyên hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            e.Cancel = false;
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item)
            {
                _cart.Remove(item);
                UpdateCartDisplay();
            }
            txtBarcode.Focus();
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            if (_cart.Count > 0)
            {
                var confirm = MessageBox.Show("Bạn có chắc muốn hủy toàn bộ giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;
            }
            ResetSale();
            txtBarcode.Focus();
        }

        // Đưa màn hình về trạng thái sẵn sàng cho khách tiếp theo
        private void ResetSale()
        {
            _cart.Clear();
            UpdateCartDisplay();
            txtCashReceived.Clear();
            txtCustomerPhone.Clear();
            _memberPhone = string.Empty;
            _lastLookupPhone = string.Empty;
            SetCustomerLabel("Khách vãng lai", Color.Gray);
        }

        // ================== TIỀN THỪA ==================

        private void txtCashReceived_TextChanged(object? sender, EventArgs e)
        {
            CalculateChange();
        }

        private bool TryGetCash(out decimal cash) =>
            decimal.TryParse(txtCashReceived.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out cash);

        private void CalculateChange()
        {
            decimal total = _cart.Sum(x => x.TotalPrice);
            if (TryGetCash(out decimal cashReceived))
            {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        // ================== KHÁCH HÀNG THÂN THIẾT ==================

        private void SetCustomerLabel(string text, Color color)
        {
            lblCustomerName.Text = text;
            lblCustomerName.ForeColor = color;
        }

        private async void txtCustomerPhone_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LookupCustomerAsync();
                txtBarcode.Focus();
            }
        }

        private async void txtCustomerPhone_Leave(object? sender, EventArgs e)
        {
            // Chỉ tra cứu lại khi số điện thoại thay đổi so với lần tra cứu trước
            if (txtCustomerPhone.Text.Trim() != _lastLookupPhone)
            {
                await LookupCustomerAsync();
            }
        }

        // Tra cứu khách theo SĐT: GET /api/customers/by-phone/{phone}
        private async Task LookupCustomerAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            _lastLookupPhone = phone;
            _memberPhone = string.Empty;

            if (phone == string.Empty)
            {
                SetCustomerLabel("Khách vãng lai", Color.Gray);
                return;
            }

            try
            {
                var response = await ApiClientService.Client.GetAsync($"customers/by-phone/{Uri.EscapeDataString(phone)}");
                if (response.IsSuccessStatusCode)
                {
                    var customer = await response.Content.ReadFromJsonAsync<CustomerDto>();
                    if (customer != null)
                    {
                        _memberPhone = customer.PhoneNumber;
                        SetCustomerLabel($"{customer.CustomerName}\nHạng {customer.MembershipRank} • {customer.RewardPoints} điểm", Color.FromArgb(27, 94, 32));
                        return;
                    }
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    SetCustomerLabel("Chưa có thẻ thành viên với SĐT này\n(tính như khách vãng lai)", Theme.Warning);
                }
                else
                {
                    string msg = await ApiClientService.ReadErrorMessageAsync(response, "Không tra cứu được khách hàng!");
                    SetCustomerLabel(msg, Theme.Danger);
                }
            }
            catch (Exception ex)
            {
                SetCustomerLabel("Lỗi kết nối: " + ex.Message, Theme.Danger);
            }
        }

        // ================== THANH TOÁN ==================

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Bảo đảm thông tin khách thân thiết khớp với số điện thoại đang nhập
            if (txtCustomerPhone.Text.Trim() != _lastLookupPhone)
            {
                await LookupCustomerAsync();
            }
            if (txtCustomerPhone.Text.Trim() != string.Empty && _memberPhone == string.Empty)
            {
                var ask = MessageBox.Show("Số điện thoại này chưa là khách hàng thân thiết nên sẽ không được tích điểm.\nTiếp tục thanh toán như khách vãng lai?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (ask != DialogResult.Yes) return;
            }

            // Kiểm tra tiền khách đưa
            decimal total = _cart.Sum(x => x.TotalPrice);
            if (!TryGetCash(out decimal cash) || cash < total)
            {
                MessageBox.Show("Tiền khách đưa chưa đủ để thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCashReceived.Focus();
                return;
            }

            var orderRequest = new
            {
                CashierUsername = SessionManager.CurrentUsername,
                CustomerPhone = _memberPhone,
                Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
            };

            btnCheckout.Enabled = false; // Chống bấm đúp gây tạo 2 hóa đơn
            try
            {
                var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", orderRequest);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<CheckoutResultDto>();
                    string change = $"{cash - total:N0} đ";
                    string detail = result == null
                        ? "Thanh toán thành công!"
                        : $"Thanh toán thành công!\nMã hóa đơn: #{result.OrderId}\nTổng tiền: {result.TotalAmount:N0} đ\nTiền thừa trả khách: {change}"
                          + (result.PointsEarned > 0 ? $"\nĐiểm tích lũy cộng thêm: +{result.PointsEarned}" : string.Empty);
                    MessageBox.Show(detail, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetSale();
                }
                else
                {
                    string msg = await ApiClientService.ReadErrorMessageAsync(response, "Thanh toán thất bại từ máy chủ!");
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckout.Enabled = true;
                txtBarcode.Focus();
            }
        }
    }
}
