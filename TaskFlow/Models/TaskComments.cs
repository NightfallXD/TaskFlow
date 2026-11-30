using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models
{
    public class TaskComment
    {
        public int CommentId { get; set; }

        [Required]
        public int TaskId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Comment cannot be empty.")]
        [StringLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual TodoTask Task { get; set; } = null!;

        public virtual ApplicationUser User { get; set; } = null!;
    }
}