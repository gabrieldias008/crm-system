namespace CRMSystem.Web.Models.Tasks
{
    public class TaskViewModel
    {
        public int TaskItemId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public int AssignedToId { get; set; }
        public string AssignedToName { get; set; } = string.Empty;
        public int? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public int? OpportunityId { get; set; }
        public string? OpportunityTitle { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
