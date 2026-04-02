using System.ComponentModel.DataAnnotations;

namespace IMS.Models.Dtos
{
    public class ResetPasswordDto
    {
        [Required]
        public string Token { get; set; }

        [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm")]
        [MinLength(6, ErrorMessage = "Fjalëkalimi duhet të ketë së paku 6 karaktere")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Konfirmimi i fjalëkalimit është i detyrueshëm")]
        [Compare("NewPassword", ErrorMessage = "Fjalëkalimet nuk përputhen")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
