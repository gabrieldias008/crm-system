using System.Diagnostics.Eventing.Reader;

namespace CRMSystem.Api.DTOs.Interactions
{
    public class InteractionResponseDto
    {
        public int InteractionId { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public int? ContactId { get; set; }
        public string? ContactName { get; set; }
        public int? OpportunityId { get; set; }
        public string? OpportunityTitle { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int InteractionTypeId { get; set; }
        public string InteractionTypeName { get; set; } = string.Empty;
        public DateTime OccurredAt { get; set; }
        public string Summary { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool CompanyIsActive { get; set; }
        public bool IsSystem { get; set; }
    }
}