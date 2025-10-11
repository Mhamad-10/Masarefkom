using System.ComponentModel.DataAnnotations;

namespace Masarefkom.DTO_s
{
    public class AddExpenseDTO
    {
        [Required (ErrorMessage = "Amount is required")]
        public decimal Amount { get; set; }
        public int CategoryId { get; set; }
    }
}
