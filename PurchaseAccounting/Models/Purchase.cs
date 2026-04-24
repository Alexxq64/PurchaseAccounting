using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PurchaseAccounting.Models
{
    public class Purchase
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string PurchaseNumber { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        // Внешние ключи
        public int SupplierId { get; set; }
        public int ProductId { get; set; }
        public int StatusId { get; set; }
        public int ResponsibleId { get; set; }

        // Данные закупки
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Sum { get; set; }

        [MaxLength(500)]
        public string? Note { get; set; }

        // Для оптимистической блокировки
        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        // Дата проведения (при смене статуса на "Принята")
        public DateTime? ApprovedDate { get; set; }

        // Навигационные свойства
        [ForeignKey("SupplierId")]
        public virtual Supplier Supplier { get; set; } = null!;

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;

        [ForeignKey("StatusId")]
        public virtual Status Status { get; set; } = null!;

        [ForeignKey("ResponsibleId")]
        public virtual Employee Responsible { get; set; } = null!;
    }
}