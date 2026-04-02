using System.ComponentModel.DataAnnotations;

namespace IMS.Models.Dtos
{
    public class ForgotPasswordDto
    {
        [Required(ErrorMessage = "Email është i detyrueshëm")]
        [EmailAddress(ErrorMessage = "Email nuk është valide")]
        public string Email { get; set; }
    }
}
