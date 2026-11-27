using System.ComponentModel.DataAnnotations;

namespace ecommerce_api.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(0.01, 1000000)]
        public decimal Price { get; set; }

        [Range(0, 100000)]
        public int Stock { get; set; }

        public string? ImageUrl { get; set; }

        public int CategoryId { get; set; }
    }
}
