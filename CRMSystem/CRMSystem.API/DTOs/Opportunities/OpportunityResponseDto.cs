using CRMSystem.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.Opportunities
{
    public class OpportunityResponseDto
    {
        public int OpportunityId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public int? ContactId { get; set; }
        public string? ContactName { get; set; }
        public int OwnerId { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public int StageId { get; set; }
        public string StageName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateOnly? ExpectedCloseDate { get; set; }
        public DateTime? ClosedAt { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public bool CompanyIsActive { get; set; }
    }
}
