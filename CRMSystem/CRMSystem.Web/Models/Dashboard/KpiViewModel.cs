namespace CRMSystem.Web.Models.Dashboard
{
    public class KpiViewModel
    {
        public decimal OpenAmount { get; set; }
        public decimal WonAmount { get; set; }
        public decimal ConversionRate { get; set; }
        public int OverdueTasks { get; set; }
    }
}
