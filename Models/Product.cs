
using System.ComponentModel.DataAnnotations;

namespace CustomADODataService.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(100)]
        public string ProductName { get; set; } = string.Empty;

        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Range(0, 99999999)]
        public decimal Price { get; set; }

        [Range(0, 100000)]
        public int Stock { get; set; }
    }
}
