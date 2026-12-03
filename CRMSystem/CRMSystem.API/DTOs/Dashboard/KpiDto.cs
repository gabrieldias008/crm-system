namespace CRMSystem.Api.DTOs.Dashboard
{
    public class KpiDto
    {
        public decimal OpenAmount { get; set; }
        public decimal WonAmount { get; set; }
        public decimal ConversionRate { get; set; }
        public int OverdueTasks { get; set; }
    }
}