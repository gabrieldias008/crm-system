namespace CRMSystem.Api.DTOs.Dashboard
{
    public class StageSummaryDto
    {
        public string StageName { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal TotalAmount { get; set; }
    }
}