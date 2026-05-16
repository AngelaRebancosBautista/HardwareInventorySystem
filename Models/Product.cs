using System.ComponentModel.DataAnnotations;

namespace HardwareInventorySystem.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string ProductName { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}