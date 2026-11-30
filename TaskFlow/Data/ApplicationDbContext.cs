using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Models;

namespace TaskFlow.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Database tables
        public DbSet<TodoTask> Tasks { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<TaskComment> TaskComments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            
            base.OnModelCreating(builder);
            // Explicitly define primary keys
            builder.Entity<TodoTask>()
                .HasKey(t => t.TaskId);

            builder.Entity<TaskComment>()
                .HasKey(c => c.CommentId);

            // TaskCode must be unique
            builder.Entity<TodoTask>()
                .HasIndex(t => t.TaskCode)
                .IsUnique();

            // Category to Tasks (One-to-Many)
            builder.Entity<TodoTask>()
                .HasOne(t => t.Category)
                .WithMany(c => c.Tasks)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // User to Tasks (One-to-Many)
            builder.Entity<TodoTask>()
                .HasOne(t => t.User)
                .WithMany(u => u.Tasks)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Task to Comments (One-to-Many)
            builder.Entity<TaskComment>()
                .HasOne(c => c.Task)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            // User to Comments (One-to-Many)
            builder.Entity<TaskComment>()
                .HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Category>().HasData(
                new Category
                {
                    CategoryId = 1,
                    Name = "School",
                    Description = "College assignments and studying"
                },
                new Category
                {
                    CategoryId = 2,
                    Name = "Work",
                    Description = "Work-related activities"
                },
                new Category
                {
                    CategoryId = 3,
                    Name = "Personal",
                    Description = "Personal activities and errands"
                }
            );
        }
    }
}