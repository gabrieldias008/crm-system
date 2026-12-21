namespace CRMSystem.Api.Models
{
    public class LossReason
    {
        public int LossReasonId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
