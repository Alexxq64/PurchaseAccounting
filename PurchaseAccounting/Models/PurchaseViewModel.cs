using System;

namespace PurchaseAccounting.Models
{
    public class PurchaseViewModel
    {
        public int Id { get; set; }
        public string PurchaseNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Sum { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public string ResponsibleName { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
    }
}