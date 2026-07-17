using Microsoft.EntityFrameworkCore;
using TODO_API_WEEK11.Models;
namespace TODO_API_WEEK11.Data
{
    public class TodoDbContext : DbContext 
    {
        public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
        {
        }
        public DbSet<TodoItem> TodoItems { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TodoItem>()
                .Property(t => t.CreatedAt)
                .HasDefaultValueSql("datetime('now')");

            modelBuilder.Entity<TodoItem>()
                .Property(t => t.IsCompleted)
                .HasDefaultValue(false);

            modelBuilder.Entity<TodoItem>()
                .Property(t => t.Priority)
                .HasDefaultValue("Medium");

            // Configure User → TodoItem relationship
            modelBuilder.Entity<TodoItem>()
                .HasOne(t => t.User)
                .WithMany(u => u.TodoItems)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
