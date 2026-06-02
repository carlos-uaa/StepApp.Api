using StepApp.Api.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace StepApp.Api.Entities
{
    public class TaskItem
    {
        [Key]
        public Guid Id { get; set; }
        [Required, MaxLength(100)]
        public string Title { get; set; } = string.Empty;
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        public TaskType Type { get; set; }
        public Status Status { get; set; }
        public Severity Severity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
