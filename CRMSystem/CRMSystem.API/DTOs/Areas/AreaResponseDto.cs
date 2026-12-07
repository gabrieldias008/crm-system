using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.Areas
{
    public class AreaResponseDto
    {
        public int AreaId { get; set; }
        public string AreaName { get; set; } = string.Empty;
    }
}
