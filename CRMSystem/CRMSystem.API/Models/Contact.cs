using System.ComponentModel.DataAnnotations;
namespace CRMSystem.Api.Models
{
    public class Contact
    {
        public int ContactId { get; set; }
        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        [MaxLength(255)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? JobTitle { get; set; }

        [MaxLength(255)]
        public string? Email { get; set; }

        [MaxLength(30)]
        public string? PhoneNumber { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
