using System.ComponentModel.DataAnnotations;

namespace Homework20_ASP.NET.Models
{
    public class TodoItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите заголовок задачи")]
        [StringLength(200, ErrorMessage = "Заголовок должен быть не длиннее 200 символов")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Описание должно быть не длиннее 1000 символов")]
        public string? Description { get; set; }

        [Display(Name = "Выполнено")]
        public bool IsCompleted { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
