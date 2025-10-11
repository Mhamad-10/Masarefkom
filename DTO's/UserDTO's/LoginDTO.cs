using System.ComponentModel.DataAnnotations;

namespace Masarefkom.DTO_s
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [EmailAddress(ErrorMessage = "Email غير صالح")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        public string Password { get; set; } = null!;
    }
}
