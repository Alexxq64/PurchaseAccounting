using System.ComponentModel.DataAnnotations;

namespace PurchaseAccounting.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Position { get; set; }

        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    }
}