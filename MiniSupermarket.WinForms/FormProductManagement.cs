using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    // Quản lý Sản phẩm & Kho hàng (dành cho: Warehouse, Admin)
    public partial class FormProductManagement : Form
    {
        public FormProductManagement()
        {
            InitializeComponent();
            Theme.StyleGrid(dgvProducts);
            Theme.StyleButton(btnSearch, Theme.Info);
            Theme.StyleButton(btnLoad, Theme.Gray);
            Theme.StyleButton(btnAdd, Theme.Success);
            Theme.StyleButton(btnUpdate, Theme.Warning);
            Theme.StyleButton(btnDelete, Theme.Danger);
            Theme.StyleButton(btnClear, Theme.Gray);

            // Đổi tiêu đề cột sang tiếng Việt mỗi khi bảng nạp dữ liệu
            dgvProducts.DataBindingComplete += (s, e) =>
            {
                Theme.SetHeaders(dgvProducts,
                    ("ProductId", "Mã SP", 8f), ("Barcode", "Mã vạch", 18f), ("ProductName", "Tên sản phẩm", 30f),
                    ("Price", "Đơn giá", 14f), ("StockQuantity", "Tồn kho", 10f), ("CategoryName", "Nhóm hàng", 20f));
                if (dgvProducts.Columns.Contains("CategoryId")) dgvProducts.Columns["CategoryId"].Visible = false;
                if (dgvProducts.Columns.Contains("Price"))
                {
                    dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N0";
                    dgvProducts.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            };
        }

        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            await LoadCategoriesToComboAsync();
            await LoadProductsAsync();
        }

        // Nạp danh mục cho ô chọn nhóm hàng (form nhập) và ô lọc (thanh tìm kiếm)
        private async Task LoadCategoriesToComboAsync()
        {
            try
            {
                var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? new List<CategoryDto>();

                cboCategory.DataSource = new List<CategoryDto>(categories);
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";

                // Ô lọc có thêm mục "Tất cả" (Id = 0)
                var filterList = new List<CategoryDto> { new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" } };
                filterList.AddRange(categories);
                cboFilterCategory.DataSource = filterList;
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products");
                dgvProducts.DataSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================== TÌM KIẾM & LỌC ==================

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtSearchBarcode.Clear();
            if (cboFilterCategory.Items.Count > 0) cboFilterCategory.SelectedIndex = 0;
            await LoadProductsAsync();
        }

        private async void txtSearchBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SearchProductsAsync();
            }
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            await SearchProductsAsync();
        }

        // GET /api/products/search?keyword=...&categoryId=...
        private async Task SearchProductsAsync()
        {
            try
            {
                string keyword = txtSearchBarcode.Text.Trim();
                int categoryId = cboFilterCategory.SelectedValue is int id ? id : 0;

                string url = $"products/search?keyword={Uri.EscapeDataString(keyword)}&categoryId={categoryId}";
                var result = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>(url);
                dgvProducts.DataSource = result;

                if (result == null || result.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================== CRUD ==================

        // Click vào một dòng: đưa dữ liệu lên các ô nhập để chuẩn bị Sửa/Xóa
        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvProducts.Rows[e.RowIndex].DataBoundItem is not ProductDto p) return;

            txtId.Text = p.ProductId.ToString();
            txtBarcode.Text = p.Barcode;
            txtProductName.Text = p.ProductName;
            nudPrice.Value = Math.Min(nudPrice.Maximum, Math.Max(nudPrice.Minimum, p.Price));
            nudStock.Value = Math.Min(nudStock.Maximum, Math.Max(nudStock.Minimum, p.StockQuantity));
            cboCategory.SelectedValue = p.CategoryId; // Chọn đúng nhóm hàng của sản phẩm
        }

        // Kiểm tra dữ liệu nhập trước khi gọi API
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Mã vạch và tên sản phẩm không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cboCategory.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            var newProd = new
            {
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                CategoryId = (int)cboCategory.SelectedValue!
            };

            var res = await ApiClientService.Client.PostAsJsonAsync("products", newProd);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
                ClearInputs();
            }
            else
            {
                string msg = await ApiClientService.ReadErrorMessageAsync(res, "Thêm mới sản phẩm thất bại!");
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputs()) return;

            int id = int.Parse(txtId.Text);
            var updateProd = new
            {
                ProductId = id,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                CategoryId = (int)cboCategory.SelectedValue!
            };

            var res = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", updateProd);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
            }
            else
            {
                string msg = await ApiClientService.ReadErrorMessageAsync(res, "Cập nhật thất bại!");
                MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtId.Text);
            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = await ApiClientService.Client.DeleteAsync($"products/{id}");
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    string msg = await ApiClientService.ReadErrorMessageAsync(res, "Xóa sản phẩm thất bại!");
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            nudPrice.Value = 0;
            nudStock.Value = 0;
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
        }
    }
}
