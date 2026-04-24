using System.Security.Cryptography;
using System.Text;
using PurchaseAccounting.Data;
using PurchaseAccounting.Models;

namespace PurchaseAccounting.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private User? _currentUser;

        public AuthService()
        {
            _context = new AppDbContext();
        }

        public User? Login(string username, string password)
        {
            var hash = HashPassword(password);
            var user = _context.Users
                .FirstOrDefault(u => u.Username == username && u.PasswordHash == hash && u.IsActive);

            if (user != null)
            {
                _currentUser = user;
            }

            return _currentUser;
        }

        public User? GetCurrentUser()
        {
            return _currentUser;
        }

        public void Logout()
        {
            _currentUser = null;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToHexString(hash).ToLower();
        }
    }
}