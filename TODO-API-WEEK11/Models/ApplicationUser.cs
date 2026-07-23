using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TODO_API_WEEK11.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
       

        public List<TodoItem> TodoItems { get; set; } = new();
    }
}