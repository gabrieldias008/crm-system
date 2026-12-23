namespace CRMSystem.Api.Models
{
    public class StageHistory
    {
        public int StageHistoryId { get; set; }

        public int OpportunityId { get; set; }
        public Opportunity Opportunity { get; set; } = null!;

        public int FromStageId { get; set; }
        public Stage FromStage { get; set; } = null!;

        public int ToStageId { get; set; }
        public Stage ToStage { get; set; } = null!;

        public int ChangedByUserId { get; set; }
        public User ChangedByUser { get; set; } = null!;

        public DateTime ChangedAt { get; set; }

        public int? LossReasonId { get; set; }
        public LossReason? LossReason { get; set; }
    }
}