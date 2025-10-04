using Microsoft.AspNetCore.Identity;

namespace Masarefkom.Models
{
    public class ApplicationUser : IdentityUser
        
    {

        public String FirstName { get; set; } = null!;
        public String LastName { get; set; } = null!;

        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}
