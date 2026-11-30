using System.ComponentModel.DataAnnotations;
namespace CRMSystem.Api.Models
{
    public class Stage
    {
        public int StageId { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public int Position { get; set; }
    }
}