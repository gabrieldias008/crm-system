using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace CRMSystem.Api.Models
{
    public class Opportunity
    {
        public int OpportunityId { get; set; }

        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;
        public int? ContactId { get; set; }
        public Contact? Contact { get; set; }
        public int OwnerId { get; set; }
        public User Owner { get; set; } = null!;
        public int StageId { get; set; }
        public Stage Stage { get; set; } = null!;

        [Precision(18, 2)]
        public decimal Amount { get; set; }
        public DateOnly? ExpectedCloseDate { get; set; }
        public DateTime? ClosedAt { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public LossReason? LossReason { get; set; }
        public int? LossReasonId { get; set; }
    }
}