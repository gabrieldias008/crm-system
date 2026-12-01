using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.Interactions
{
    public class InteractionCreateDto
    {
        public int CompanyId { get; set; }

        public int? ContactId { get; set; }

        public int? OpportunityId { get; set; }

        public int UserId { get; set; }

        public int InteractionTypeId { get; set; }

        public DateTime OccurredAt { get; set; }

        [Required]
        public string Summary { get; set; } = string.Empty;
    }
}