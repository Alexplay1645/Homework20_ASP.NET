using Homework20_ASP.NET.Data;
using Homework20_ASP.NET.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace Homework20_ASP.NET.Pages
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _db;
        public EditModel(AppDbContext db) => _db = db;

        [BindProperty]
        public TodoItem Item { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Item = await _db.TodoItems.FindAsync(id) ?? throw new InvalidOperationException("Task not found");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var existing = await _db.TodoItems.FindAsync(Item.Id);
            if (existing == null) return NotFound();

            existing.Title = Item.Title;
            existing.Description = Item.Description;
            existing.IsCompleted = Item.IsCompleted;

            await _db.SaveChangesAsync();
            return RedirectToPage("/Index");
        }
    }
}
