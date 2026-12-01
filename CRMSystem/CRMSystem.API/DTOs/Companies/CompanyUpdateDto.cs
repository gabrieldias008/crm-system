using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.Companies
{
    public class CompanyUpdateDto
    {
        [Required]
        [MaxLength(255)]
        public string CompanyName { get; set; } = string.Empty;
        public int AreaId { get; set; }
        [MaxLength(255)]
        public string? StreetAddress { get; set; }
        [MaxLength(100)]
        public string? City { get; set; }
        [MaxLength(20)]
        public string? PostalCode { get; set; }
        [MaxLength(100)]
        public string? Country { get; set; }
        [MaxLength(30)]
        public string? PhoneNumber { get; set; }
        [MaxLength(255)]
        public string? Email { get; set; }
        [MaxLength(255)]
        public string? Website { get; set; }
        public bool IsActive { get; set; }
    }
}