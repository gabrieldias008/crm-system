using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.Companies
{
    public class CompanyOwnerDto
    {
        [Range(1, int.MaxValue)]
        public int NewOwnerId { get; set; }
    }
}