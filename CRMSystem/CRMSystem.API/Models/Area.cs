using System.ComponentModel.DataAnnotations;
namespace CRMSystem.Api.Models
{
    public class Area
    {
        public int AreaId { get; set; }

        [MaxLength(100)] 
        public string AreaName { get; set; } = string.Empty;
    }
}
