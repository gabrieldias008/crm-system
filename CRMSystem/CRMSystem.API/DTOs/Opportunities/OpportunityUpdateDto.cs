using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.Opportunities
{
    public class OpportunityUpdateDto
    {
        [MaxLength(255)]
        [Required]
        public string Title { get; set; } = string.Empty;
        public int? ContactId { get; set; }
        public int OwnerId { get; set; }
        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }
        public DateOnly? ExpectedCloseDate { get; set; }
        public string? Notes { get; set; }
        public bool IsActive { get; set; }
    }
}
