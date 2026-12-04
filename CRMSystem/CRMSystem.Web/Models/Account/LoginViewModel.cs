using System.ComponentModel.DataAnnotations;

namespace CRMSystem.Web.Models.Account
{
    public class LoginViewModel
    {
        [Display(Name = "Email")]
        [Required(ErrorMessage = "Introduza o seu email.")]
        [EmailAddress(ErrorMessage = "Introduza um email válido, por exemplo nome@empresa.pt.")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Password")]
        [Required(ErrorMessage = "Introduza a sua password.")]
        [MaxLength(100, ErrorMessage = "A password não pode ter mais de 100 caracteres.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}