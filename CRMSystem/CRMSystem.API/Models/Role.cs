using System.ComponentModel.DataAnnotations;
namespace CRMSystem.Api.Models
{
    public class Role
    {
        public int RoleId { get; set; }
        [MaxLength(50)]
        public string RoleName { get; set; } = string.Empty;
    }
}
