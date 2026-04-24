using System.ComponentModel.DataAnnotations;

namespace PurchaseAccounting.Models
{
    public class Supplier
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(12)]
        public string? INN { get; set; }

        [MaxLength(200)]
        public string? ContactPerson { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    }
}