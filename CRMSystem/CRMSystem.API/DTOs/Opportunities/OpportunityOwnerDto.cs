using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.Opportunities
{
    public class OpportunityOwnerDto
    {
        [Range(1, int.MaxValue)]
        public int NewOwnerId { get; set; }
    }
}