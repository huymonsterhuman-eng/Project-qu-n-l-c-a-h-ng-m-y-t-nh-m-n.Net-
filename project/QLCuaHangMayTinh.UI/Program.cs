namespace QLCuaHangMayTinh.UI;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new frmLogin());
    }
}
