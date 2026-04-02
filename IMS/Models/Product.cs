using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMS.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Emri i produktit është i detyrueshëm.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Emri duhet të ketë të paktën 2 shkronja.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Required]
        [Range(0, 10000)]
        public int Stock { get; set; }

        [Url]
        public string? ImageUrl { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
