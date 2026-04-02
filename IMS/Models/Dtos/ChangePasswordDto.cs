using System.ComponentModel.DataAnnotations;

namespace IMS.Models.Dtos
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Fjalëkalimi aktual është i detyrueshëm")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fjalëkalimi i ri është i detyrueshëm")]
        [MinLength(6, ErrorMessage = "Fjalëkalimi duhet të ketë së paku 6 karaktere")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Konfirmimi i fjalëkalimit është i detyrueshëm")]
        [Compare("NewPassword", ErrorMessage = "Fjalëkalimet nuk përputhen")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
