using Masarefkom.Data;
using Masarefkom.DTO_s;
using Masarefkom.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Masarefkom.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize] // User Token needed
    public class ExpenseController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ExpenseController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("AddExpense")]
        public async Task<IActionResult> AddExpense([FromBody] AddExpenseDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized(new { Message = "يجب تسجيل الدخول اولا" });
            }
            var modelToSave = new Expense
            {
                Amount = model.Amount,
                CategoryId = model.CategoryId,
                Date = DateTime.Now,
                UserId = userId.Value
            };
            _context.Expenses.Add(modelToSave);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "تم اضافة المصروف بنجاح", model });
        }
        [HttpGet("GetAllUserExpense")]
        public async Task<IActionResult> GetAllUserExpense()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized(new { Message = "يجب تسجيل الدخول اولا" });
            }
            var expenses =await _context.Expenses
                .Where(e => e.UserId == userId.Value)
                .Include(e => e.Category)
                 .Select(e => new
                 {
                     e.ExpenseId,
                     e.Amount,
                     e.Date,
                     CategoryName = e.Category.CategoryName
                 })
                .ToListAsync();
            return Ok(expenses);
        }
        [HttpGet("GetDayExpense")]
        public async Task<IActionResult> GetDayExpense()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized(new { Message = "يجب تسجيل الدخول اولا" });
            }
            var today = DateTime.Today;
            var totalExpense = await _context.Expenses
                .Where(e => e.UserId == userId.Value && e.Date.Date == today)
                .SumAsync(e => (decimal?)e.Amount) ?? 0;
            var DayExpense = await _context.Expenses
                .Where(e => e.UserId == userId.Value && e.Date.Date == today)
                .Select(e => new
                {
                    e.ExpenseId,
                    e.Amount,
                    e.Date,
                    CategoryName = e.Category.CategoryName
                }).ToListAsync();
            return Ok(new { 
                DayExpense , 
                TotalExpense = totalExpense  });
        }
        [HttpGet("GetMonthExpense")]
        public async Task<IActionResult> GetMonthExpense()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized(new { Message = "يجب تسجيل الدخول اولا" });
            }
            var today = DateTime.Today;
            var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);
            var totalExpense = await _context.Expenses
                .Where(e => e.UserId == userId.Value && e.Date.Date >= firstDayOfMonth && e.Date.Date <= today)
                .SumAsync(e => (decimal?)e.Amount) ?? 0;
            var MonthExpense = await _context.Expenses
                .Where(e => e.UserId == userId.Value && e.Date.Date >= firstDayOfMonth && e.Date.Date <= today)
                .Select(e => new
                {
                    e.ExpenseId,
                    e.Amount,
                    e.Date,
                    CategoryName = e.Category.CategoryName
                }).ToListAsync();
            return Ok(new
            {
                MonthExpense,
                TotalExpense = totalExpense
            });
        }
        [HttpGet("DayExpenseByCategory")]
        public async Task<IActionResult> DayExpenseByCategory()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized(new { Message = "يجب تسجيل الدخول اولا" });
            }
            var today = DateTime.Today;
            var ExpenseByCategory = await _context.Expenses
                .Where(e => e.UserId == userId.Value && e.Date.Date == today)
                .GroupBy(e => e.Category.CategoryName)
                .Select(g => new
                {
                    CategoryName = g.Key,
                    TotalAmount = g.Sum(e => e.Amount)
                }).ToListAsync();   
            return Ok(ExpenseByCategory);
        }
    }
}