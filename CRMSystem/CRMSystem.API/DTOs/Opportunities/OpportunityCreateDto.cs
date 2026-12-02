using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.Opportunities
{
    //Não leva stageId porque estamos a criar uma oportunidade então o server mete ela como "Novo" que é o stage 1
    public class OpportunityCreateDto
    {
        [MaxLength(255)]
        [Required]
        public string Title { get; set; } = string.Empty;
        [Range(1, int.MaxValue)]
        public int CompanyId { get; set; }
        public int? ContactId { get; set; }
        public int? OwnerId { get; set; }
        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }
        public DateOnly? ExpectedCloseDate { get; set; }
        public string? Notes { get; set; }
    }
}
