using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(50)]
        public string FullName { get; set; } = string.Empty;

        // Tasks created by this user
        public virtual ICollection<TodoTask> Tasks { get; set; }
            = new List<TodoTask>();

        // Comments created by this user
        public virtual ICollection<TaskComment> Comments { get; set; }
            = new List<TaskComment>();
    }
}