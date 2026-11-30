using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.Models
{
    public class Company
    {
        public int CompanyId { get; set; }
        [MaxLength(255)]
        public string CompanyName { get; set; } = string.Empty;
        public int OwnerId { get; set; }       // a chave estrangeira (o número, é o que fica na coluna)
        public User Owner { get; set; } = null!; // o objeto ligado, para navegar por exemplo: company.Owner.FullName
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public int AreaId { get; set; }
        public Area Area { get; set; } = null!;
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
    }
}
