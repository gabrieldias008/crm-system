namespace CRMSystem.Web.Models.Dashboard
{
    public class ClosingSoonViewModel
    {
        public int OpportunityId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string StageName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateOnly? ExpectedCloseDate { get; set; }
    }
}
