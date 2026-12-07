using CRMSystem.Web.Models.Tasks;

namespace CRMSystem.Web.Models.Dashboard
{
    public class DashboardViewModel
    {
        public KpiViewModel Kpis { get; set; } = new();
        public List<StageSummaryViewModel> Pipeline { get; set; } = new();
        public List<ClosingSoonViewModel> ClosingSoon { get; set; } = new();
        public List<TaskViewModel> MyTasks { get; set; } = new();
        public List<RecentInteractionViewModel> RecentActivity { get; set; } = new();
        public List<UserPerformanceViewModel>? ByUser { get; set; }
    }
}