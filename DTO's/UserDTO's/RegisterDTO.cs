using System.ComponentModel.DataAnnotations;

namespace Masarefkom.DTO_s
{
    public class RegisterDTO
    {
        [Required(ErrorMessage ="هذا الحقل مطلوب ")]
        [MaxLength(15,ErrorMessage ="الاسم الاول لا يجب ان يتجاوز ال15 حرف")]
        public string FirstName { get; set; } = null!;
        [Required(ErrorMessage = "هذا الحقل مطلوب ")]
        [MaxLength(15, ErrorMessage = "الاسم الاخير لا يجب ان يتجاوز ال15 حرف")]
        public string LastName { get; set; } = null!;
        [Required(ErrorMessage = "هذا الحقل مطلوب ")]
        [EmailAddress(ErrorMessage = "Email غير صالح")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "هذا الحقل مطلوب ")]
        [MinLength (6,ErrorMessage ="كلمة المرور يجب ان لا تقل عن 6 أحرف ")]
        public string Password { get; set; } = null!;
        [Required(ErrorMessage = "هذا الحقل مطلوب ")]
        [Compare("Password",ErrorMessage ="كلمة المرور غير مطابقة")]
        
        public string ConfirmPassword { get; set; } = null!;
    }
}
