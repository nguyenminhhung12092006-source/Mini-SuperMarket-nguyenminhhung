namespace MiniSupermarket.WinForms
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            this.Text += $" - Quyền hiện tại: {SessionManager.CurrentRole}";
        }

        private void btnCategories_Click(object? sender, EventArgs e)
        {
            new FormCategoryManagement().Show();
        }

        private void btnCustomers_Click(object? sender, EventArgs e)
        {
            new FormCustomerManagement().Show();
        }
    }
}
