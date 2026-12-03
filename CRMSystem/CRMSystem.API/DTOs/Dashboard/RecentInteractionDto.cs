namespace CRMSystem.Api.DTOs.Dashboard
{
    public class RecentInteractionDto
    {
        public int InteractionId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string InteractionTypeName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime OccurredAt { get; set; }
        public string Summary { get; set; } = string.Empty;
    }
}