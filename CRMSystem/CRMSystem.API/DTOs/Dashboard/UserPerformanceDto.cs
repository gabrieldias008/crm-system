namespace CRMSystem.Api.DTOs.Dashboard
{
    public class UserPerformanceDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int OpenOpportunities { get; set; }
        public int WonOpportunities { get; set; }
        public decimal WonAmount { get; set; }
    }
}