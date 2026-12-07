using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Api.DTOs.InteractionTypes
{
    public class InteractionTypeResponseDto
    {
        public int InteractionTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
