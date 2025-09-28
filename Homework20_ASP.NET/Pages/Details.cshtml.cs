using Homework20_ASP.NET.Data;
using Homework20_ASP.NET.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace Homework20_ASP.NET.Pages
{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _db;
        public DetailsModel(AppDbContext db) => _db = db;

        public TodoItem Item { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Item = await _db.TodoItems.FindAsync(id) ?? throw new InvalidOperationException("Task not found");
            return Page();
        }
    }
}
