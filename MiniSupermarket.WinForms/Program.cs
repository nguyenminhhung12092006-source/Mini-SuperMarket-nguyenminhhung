namespace MiniSupermarket.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain()); // Form menu mở 2 phân hệ: Nhóm hàng & Khách hàng
    }
}
