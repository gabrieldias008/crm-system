using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.Auth
{
    public class RegisterDto
    {
        [Required, MaxLength(255)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(8)]
        [MaxLength(100)]
        public string Password { get; set; } = string.Empty;

        public int RoleId { get; set; }
    }
}