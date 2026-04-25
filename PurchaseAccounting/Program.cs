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

            var authService = new AuthService();
            var purchaseService = new PurchaseService();

            var loginForm = new LoginForm(authService);

            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm(authService, purchaseService));
            }
        }
    }
}