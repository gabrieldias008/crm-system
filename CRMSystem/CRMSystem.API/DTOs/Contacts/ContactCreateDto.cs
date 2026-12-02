using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.Contacts
{
    public class ContactCreateDto
    {
        [Range(1, int.MaxValue)]
        public int CompanyId { get; set; }
        [MaxLength(255)]
        [Required]
        public string FullName { get; set; } = string.Empty;
        [MaxLength(100)]
        public string? JobTitle { get; set; }
        [EmailAddress]
        [MaxLength(255)]
        public string? Email { get; set; }
        [Phone]
        [MaxLength(30)]
        public string? PhoneNumber { get; set; }
        public bool IsPrimary { get; set; }
    }
}
