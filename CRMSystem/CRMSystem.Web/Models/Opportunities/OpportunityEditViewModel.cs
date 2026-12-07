using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Web.Models.Opportunities
{
    public class OpportunityEditViewModel
    {
        [MaxLength(255)]
        [Required]
        public string Title { get; set; } = string.Empty;
        public int? ContactId { get; set; }
        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }
        public DateOnly? ExpectedCloseDate { get; set; }
        public string? Notes { get; set; }
        public bool IsActive { get; set; }
    }
}
