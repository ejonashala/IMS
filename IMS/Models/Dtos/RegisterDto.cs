using System.ComponentModel.DataAnnotations;

namespace IMS.Models.Dtos
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Emri është i detyrueshëm")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Emri duhet të ketë së paku 2 karaktere")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email është i detyrueshëm")]
        [EmailAddress(ErrorMessage = "Email nuk është valide")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm")]
        [MinLength(6, ErrorMessage = "Fjalëkalimi duhet të ketë së paku 6 karaktere")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Konfirmimi i fjalëkalimit është i detyrueshëm")]
        [Compare("Password", ErrorMessage = "Fjalëkalimet nuk përputhen")]
        [DataType(DataType.Password)]
        public string Confirm { get; set; } = string.Empty;

        public string Role { get; set; } = "User";
    }
}
