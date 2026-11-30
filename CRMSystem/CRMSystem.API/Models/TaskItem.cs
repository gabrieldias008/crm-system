using System.ComponentModel.DataAnnotations;
namespace CRMSystem.Api.Models
{
    public class TaskItem
    {
        public int TaskItemId { get; set; }
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public int AssignedToId { get; set; }
        public User AssignedTo { get; set; } = null!;
        public int? CompanyId { get; set; }
        public Company? Company { get; set; }
        public int? OpportunityId { get; set; }
        public Opportunity? Opportunity { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}