using System.ComponentModel.DataAnnotations;

namespace IMS.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Emri është i detyrueshëm.")]
        [MinLength(2, ErrorMessage = "Emri duhet të ketë të paktën 2 shkronja.")]
        public string Name { get; set; } = string.Empty;

        public List<Product>? Products { get; set; }
    }
}
