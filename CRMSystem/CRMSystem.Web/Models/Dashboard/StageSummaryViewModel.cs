namespace CRMSystem.Web.Models.Dashboard
{
    public class StageSummaryViewModel
    {
        public string StageName { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
