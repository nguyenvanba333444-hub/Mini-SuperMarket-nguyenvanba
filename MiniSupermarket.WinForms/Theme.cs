namespace MiniSupermarket.WinForms
{
    // Bảng màu & hàm tạo kiểu giao diện dùng chung cho toàn bộ các Form
    public static class Theme
    {
        public static readonly Color Primary = ColorTranslator.FromHtml("#00796B");
        public static readonly Color PrimaryDark = ColorTranslator.FromHtml("#004D40");
        public static readonly Color PrimaryLight = ColorTranslator.FromHtml("#B2DFDB");
        public static readonly Color Background = ColorTranslator.FromHtml("#F4F6F8");
        public static readonly Color Success = ColorTranslator.FromHtml("#2E7D32");
        public static readonly Color Warning = ColorTranslator.FromHtml("#EF6C00");
        public static readonly Color Danger = ColorTranslator.FromHtml("#C62828");
        public static readonly Color Info = ColorTranslator.FromHtml("#1565C0");
        public static readonly Color Gray = ColorTranslator.FromHtml("#546E7A");

        // Nút phẳng, bo màu, chữ trắng đậm
        public static void StyleButton(Button b, Color back)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
        }

        // Bảng dữ liệu: tiêu đề màu chủ đạo, dòng xen kẽ, bỏ viền thừa
        public static void StyleGrid(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 38;
            g.RowHeadersVisible = false;
            g.RowTemplate.Height = 32;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = ColorTranslator.FromHtml("#E0E0E0");
            g.DefaultCellStyle.SelectionBackColor = PrimaryLight;
            g.DefaultCellStyle.SelectionForeColor = Color.Black;
            g.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F1F8F6");
            g.AllowUserToResizeRows = false;
            g.MultiSelect = false;
        }

        // Đổi tiêu đề cột sang tiếng Việt (tên cột bên trong vẫn giữ nguyên để code cũ hoạt động)
        public static void SetHeaders(DataGridView g, params (string Name, string Header, float Weight)[] cols)
        {
            foreach (var c in cols)
            {
                if (g.Columns.Contains(c.Name))
                {
                    g.Columns[c.Name].HeaderText = c.Header;
                    g.Columns[c.Name].FillWeight = c.Weight;
                }
            }
        }
    }
}
