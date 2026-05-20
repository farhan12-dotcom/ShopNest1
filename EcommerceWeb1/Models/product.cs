using System.ComponentModel.DataAnnotations;

namespace EcommerceWeb1.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [Range(1, 1000000)]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        [Range(0, 10000)]
        public int Stock { get; set; }

        // Navigation
        public List<Review> Reviews { get; set; } = new();
    }
}
