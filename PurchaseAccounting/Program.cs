using PurchaseAccounting.Forms;
using PurchaseAccounting.Services;

namespace PurchaseAccounting
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                var authService = new AuthService();
                Application.Run(new MainForm(authService));
            }
        }
    }
}