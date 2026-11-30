using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(30, MinimumLength = 3,
            ErrorMessage = "Category name must be between 3 and 30 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Description { get; set; }

        // One category can contain many tasks
        public virtual ICollection<TodoTask> Tasks { get; set; }
            = new List<TodoTask>();
    }
}