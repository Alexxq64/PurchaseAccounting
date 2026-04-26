using System;
using System.Windows.Forms;
using OfficeOpenXml;
using PurchaseAccounting.Forms;
using PurchaseAccounting.Services;

namespace PurchaseAccounting
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ExcelPackage.License.SetNonCommercialPersonal("Student");

            ApplicationConfiguration.Initialize();

            var authService = new AuthService();
            var purchaseService = new PurchaseService();

            using var loginForm = new LoginForm(authService);

            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm(authService, purchaseService));
            }
        }
    }
}