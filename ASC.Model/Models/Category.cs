using ASC.Model.BaseTypes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ASC.Model.Models
{
    public class Category : BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public int? ParentCategoryId { get; set; }

        public virtual Category? ParentCategory { get; set; }
        public virtual ICollection<Category>? ChildCategories { get; set; }
        public virtual ICollection<Product>? Products { get; set; }
    }
}