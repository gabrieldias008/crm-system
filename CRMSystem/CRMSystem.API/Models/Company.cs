namespace CRMSystem.Api.Models
{
    public class Company
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public int OwnerId { get; set; }       // a chave estrangeira (o número, é o que fica na coluna)
        public User Owner { get; set; } = null!; // o objeto ligado, para navegar por exemplo: company.Owner.FullName
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public int AreaId { get; set; }
        public Area Area { get; set; } = null!;
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
    }
}
