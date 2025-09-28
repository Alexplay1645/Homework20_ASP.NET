using Homework20_ASP.NET.Data;
using Homework20_ASP.NET.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace Homework20_ASP.NET.Pages
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _db;
        public DeleteModel(AppDbContext db) => _db = db;

        [BindProperty]
        public TodoItem Item { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Item = await _db.TodoItems.FindAsync(id) ?? throw new InvalidOperationException("Task not found");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var existing = await _db.TodoItems.FindAsync(id);
            if (existing == null) return NotFound();

            _db.TodoItems.Remove(existing);
            await _db.SaveChangesAsync();
            return RedirectToPage("/Index");
        }
    }
}
