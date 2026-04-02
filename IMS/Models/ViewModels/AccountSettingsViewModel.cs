using System.ComponentModel.DataAnnotations;

namespace IMS.Models.ViewModels
{
    public class AccountSettingsViewModel
    {
        [Required(ErrorMessage = "Emri është i detyrueshëm")]
        [StringLength(60, ErrorMessage = "Emri nuk mund të jetë më i gjatë se 60 karaktere")]
        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}
