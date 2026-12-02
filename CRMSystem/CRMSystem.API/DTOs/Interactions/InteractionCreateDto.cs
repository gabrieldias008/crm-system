using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.Interactions
{
    public class InteractionCreateDto
    {
        [Range(1, int.MaxValue)]
        public int CompanyId { get; set; }

        public int? ContactId { get; set; }

        public int? OpportunityId { get; set; }
        [Range(1, int.MaxValue)]
        public int InteractionTypeId { get; set; }

        public DateTime OccurredAt { get; set; }

        [Required]
        public string Summary { get; set; } = string.Empty;
    }
}