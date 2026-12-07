namespace CRMSystem.Api.DTOs.Stages
{
    public class StageResponseDto
    {
        public int StageId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Position { get; set; }
    }
}
