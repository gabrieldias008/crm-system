namespace CRMSystem.Api.DTOs.StageHistory
{
    public class StageHistoryResponseDto
    {
        public int StageHistoryId { get; set; }
        public int FromStageId { get; set; }
        public string FromStageName { get; set; } = string.Empty;
        public int ToStageId { get; set; }
        public string ToStageName { get; set; } = string.Empty;
        public int ChangedByUserId { get; set; }
        public string ChangedByUserName { get; set; } = string.Empty;
        public DateTime ChangedAt { get; set; }
        public int? LossReasonId { get; set; }
        public string? LossReasonName { get; set; } 

    }
}
