using System.ComponentModel.DataAnnotations;

namespace HardwareInventorySystem.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string CategoryName { get; set; }
    }
}