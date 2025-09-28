using Homework20_ASP.NET.Models;
using Microsoft.EntityFrameworkCore;

namespace Homework20_ASP.NET.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<TodoItem> TodoItems { get; set; } = null!;
    }
}
