using ASC.Model.BaseTypes;
using System.ComponentModel.DataAnnotations;

namespace ASC.Model.Models
{
    public class Product : BaseEntity
    {
        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public decimal? DiscountPrice { get; set; }

        [Required, MaxLength(50)]
        public string SKU { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public int StockQuantity { get; set; } = 0;

        public bool IsFeatured { get; set; } = false;

        public bool IsPublished { get; set; } = true;

        // Navigation
        public virtual Category? Category { get; set; }
    }
}