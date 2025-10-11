using System.ComponentModel.DataAnnotations.Schema;

namespace Masarefkom.Models
{
    public class Expense
    {

        public int ExpenseId { get; set; }

        public decimal Amount { get; set; } = 0;

        public DateTime Date { get; set; }

        // Foreign Key  
        public int CategoryId { get; set; }

        // Navigation property
        public Category Category { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public ApplicationUser User  { get; set; } = null!;
    }
}
