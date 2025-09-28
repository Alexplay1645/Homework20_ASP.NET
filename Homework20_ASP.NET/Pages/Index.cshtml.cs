using Homework20_ASP.NET.Data;
using Homework20_ASP.NET.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Homework20_ASP.NET.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;

        public IndexModel(AppDbContext db) => _db = db;

        public List<TodoItem> Items { get; set; } = new();

        [BindProperty]
        public NewTodoModel NewItem { get; set; } = new();

        public record NewTodoModel
        {
            [Required(ErrorMessage = "Введите заголовок задачи")]
            public string Title { get; init; } = string.Empty;

            public string? Description { get; init; }
        }

        public async Task OnGetAsync()
        {
            Items = await _db.TodoItems.OrderByDescending(t => t.CreatedAt).ToListAsync();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            var todo = new TodoItem
            {
                Title = NewItem.Title,
                Description = NewItem.Description,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            };

            _db.TodoItems.Add(todo);
            await _db.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleCompleteAsync(int id)
        {
            var item = await _db.TodoItems.FindAsync(id);
            if (item == null) return NotFound();

            item.IsCompleted = !item.IsCompleted;
            await _db.SaveChangesAsync();
            return RedirectToPage();
        }
    }
}
