using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.Auth
{
    public class ChangePasswordDto
    {
        [Required]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required, MinLength(8)]
        [MaxLength (100)]
        public string NewPassword { get; set; } = string.Empty;
    }
}