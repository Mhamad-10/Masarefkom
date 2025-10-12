using Masarefkom.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using Masarefkom.Models;
using Masarefkom.DTO_s;
namespace Masarefkom.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        public readonly AppDbContext _context;
        public CategoryController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet("GetAllCategories")]
        public IActionResult GetAllCategories()
        {
            var categories = _context.Categories.ToList();
            return Ok(categories);
        }
        [HttpPost("AddCategory")]
        public async Task<IActionResult> AddCategory([FromBody] string name)
        {
            if (string.IsNullOrWhiteSpace(name) || _context.Categories.Any(c => c.CategoryName == name))
            {
                return BadRequest(new { Message = "اسم التصنيف لا يمكن ان يكون فارغا أو مكررا" });
            }
            var category = new Models.Category
            {
                CategoryName = name
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "تم اضافة التصنيف بنجاح", category });
        }
        [HttpDelete("DeleteCategory/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound(new { Message = "التصنيف غير موجود" });
            }
            var hasExpenses = _context.Expenses.Any(e => e.CategoryId == id);
            if (hasExpenses)
            {
                return BadRequest(new { Message = "لا يمكن حذف التصنيف لانه مرتبط بمصروفات" });
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "تم حذف التصنيف بنجاح" });
        }
        [HttpPut("EditCategory")]

        public async Task<IActionResult> EditCategory([FromBody] EditCategoryDTO category)
        {
            if (category == null || string.IsNullOrWhiteSpace(category.CategoryName))
            {
                return BadRequest(new { Message = "اسم التصنيف لا يمكن ان يكون فارغا" });
            }
            var categroyToUpdate = await _context.Categories.FindAsync(category.CategoryId);
            if (categroyToUpdate == null)
            {
                return NotFound(new { Message = "رقم التصنيف غير موجود" });
            }
            bool isDuplicate = _context.Categories.Any(c => c.CategoryName == category.CategoryName && c.CategoryId != category.CategoryId);
            if (isDuplicate)
            {
                return BadRequest(new { Message = "اسم التصنيف مكرر" });
            }
            categroyToUpdate.CategoryName = category.CategoryName;
            await _context.SaveChangesAsync();
            return Ok(new { Message = "تم تعديل التصنيف بنجاح",
                UpdatedCategory = new
                {
                    CategoryName = category.CategoryName,
                    CategoryId = category.CategoryId,
                }
            });
        }
    }
}