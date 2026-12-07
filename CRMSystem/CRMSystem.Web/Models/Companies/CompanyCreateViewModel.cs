    using System.ComponentModel.DataAnnotations;

    namespace CRMSystem.Web.Models.Companies
    {
        public class CompanyCreateViewModel
        {
            [MaxLength(255)]
            [Required]
            public string CompanyName { get; set; } = string.Empty;
            public int? OwnerId { get; set; }
            [Range(1, int.MaxValue)]
            public int AreaId { get; set; }
            [MaxLength(255)]
            public string? StreetAddress { get; set; }
            [MaxLength(100)]
            public string? City { get; set; }
            [MaxLength(20)]
            public string? PostalCode { get; set; }
            [MaxLength(100)]
            public string? Country { get; set; }
            [Phone]
            [MaxLength(30)]
            public string? PhoneNumber { get; set; }
            [EmailAddress]
            [MaxLength(255)]
            public string? Email { get; set; }
            [Url]
            [MaxLength(255)]
            public string? Website { get; set; }
        }
    }
