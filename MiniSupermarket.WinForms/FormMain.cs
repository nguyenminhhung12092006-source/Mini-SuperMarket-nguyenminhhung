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

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            SessionManager.JwtToken = string.Empty;
            SessionManager.CurrentRole = string.Empty;

            foreach (Form form in Application.OpenForms
                .Cast<Form>()
                .Where(form => form != this && form is not FormLogin)
                .ToList())
            {
                form.Close();
            }

            Close();
        }
    }
}
