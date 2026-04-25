using System.ComponentModel.DataAnnotations;

namespace PurchaseAccounting.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        private string _role = "User";

        [Required]
        [MaxLength(20)]
        public string Role
        {
            get => _role;
            set
            {
                _role = value ?? "User";
            }
        }

        public bool IsActive { get; set; } = true;
    }
}