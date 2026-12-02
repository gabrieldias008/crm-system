using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.Auth
{
    public class SetupDto
    {
        [Required, MaxLength(255)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(8)]
        public string Password { get; set; } = string.Empty;
    }
}