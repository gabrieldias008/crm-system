using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Web.Models.Tasks
{
    public class TaskCreateViewModel
    {
        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime DueDate { get; set; }
        [Range(1, int.MaxValue)]
        public int AssignedToId { get; set; }

        public int? CompanyId { get; set; }

        public int? OpportunityId { get; set; }
    }
}
