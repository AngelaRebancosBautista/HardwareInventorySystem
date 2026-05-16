using System.ComponentModel.DataAnnotations;

namespace HardwareInventorySystem.Models
{
    public class Supplier
    {
        public int Id { get; set; }

        [Required]
        public string SupplierName { get; set; }

        public string Contact { get; set; }
    }
}