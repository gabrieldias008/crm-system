using System.ComponentModel.DataAnnotations;
namespace CRMSystem.Api.Models
{
    public class InteractionType
    {
        public int InteractionTypeId { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
