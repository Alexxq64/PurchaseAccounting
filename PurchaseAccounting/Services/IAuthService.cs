using PurchaseAccounting.Models;

namespace PurchaseAccounting.Services
{
    public interface IAuthService
    {
        User? Login(string username, string password);
        User? GetCurrentUser();
        void Logout();
    }
}