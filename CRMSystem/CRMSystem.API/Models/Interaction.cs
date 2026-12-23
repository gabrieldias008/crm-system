namespace CRMSystem.Api.Models
{
    public class Interaction
    {
        public int InteractionId { get; set; }
        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;
        public int? ContactId { get; set; }
        public Contact? Contact { get; set; }
        public int? OpportunityId { get; set; }
        public Opportunity? Opportunity { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int InteractionTypeId { get; set; }
        public InteractionType InteractionType { get; set; } = null!;
        public DateTime OccurredAt { get; set; }
        public string Summary { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsSystem { get; set; }
    }
}