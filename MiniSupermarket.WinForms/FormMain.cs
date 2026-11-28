namespace MiniSupermarket.WinForms
{
    // Form menu chính: chọn phân hệ cần quản lý
    public class FormMain : Form
    {
        public FormMain()
        {
            Text = "Mini SuperMarket - nguyenvanba";
            ClientSize = new Size(360, 190);
            StartPosition = FormStartPosition.CenterScreen;

            var btnCategory = new Button { Text = "Quản lý Nhóm hàng", Location = new Point(60, 30), Size = new Size(240, 45) };
            var btnCustomer = new Button { Text = "Quản lý Khách hàng", Location = new Point(60, 100), Size = new Size(240, 45) };

            btnCategory.Click += (s, e) => new FormCategoryManagement().Show();
            btnCustomer.Click += (s, e) => new FormCustomerManagement().Show();

            Controls.Add(btnCategory);
            Controls.Add(btnCustomer);
        }
    }
}
