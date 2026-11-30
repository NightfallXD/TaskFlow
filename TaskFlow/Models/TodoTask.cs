using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskFlow.Models
{
    public class TodoTask
    {
        public int TaskId { get; set; }

        [Required(ErrorMessage = "Task code is required.")]
        [StringLength(15)]
        public string TaskCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Task title is required.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Title must be between 3 and 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Range(1, 3, ErrorMessage = "Select a valid priority.")]
        public int Priority { get; set; } = 2;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        // Foreign key to Category
        [Required]
        public int CategoryId { get; set; }

        public virtual Category? Category { get; set; }

        // Foreign key to ApplicationUser
        [Required]
        public string UserId { get; set; } = string.Empty;

        public virtual ApplicationUser? User { get; set; }

        // One task can have many comments
        public virtual ICollection<TaskComment> Comments { get; set; }
            = new List<TaskComment>();

        // Automatically records when a task is created
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? CompletedDate { get; set; }
    }
}