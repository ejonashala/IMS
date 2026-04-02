using System.ComponentModel.DataAnnotations;

namespace IMS.Models.Dtos
{
    public class UserLoginDto
    {
        [Required(ErrorMessage = "Email është i detyrueshëm")]
        [EmailAddress(ErrorMessage = "Email nuk është valide")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
