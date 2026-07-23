using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
namespace TODO_API_WEEK11.Models
{
    public class TodoItem 
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string? Title { get; set; } 
        [MaxLength(500)]
        public string? Description { get; set; } 
        public bool IsCompleted { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        [Required]
        [MaxLength(10)]
        public string? Priority { get; set; } // Low, Medium, High

        [Required]
        public int UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        //New
        public List<Attachment> Attachments { get; set; } = new List<Attachment>();
    }
}
