using System.ComponentModel.DataAnnotations;

namespace MultiShop.Web.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string Slug { get; set; } = string.Empty;

        // Hiérarchie (catégorie parente)
        public int? ParentCategoryId { get; set; }
        public Category? ParentCategory { get; set; }

        // Relations
        public ICollection<Category> SubCategories { get; set; } = new List<Category>();
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
