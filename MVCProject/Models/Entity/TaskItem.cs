using System.ComponentModel.DataAnnotations;

namespace MVCProject.Models.Entity
{
   

        public enum WorkStatus
        {
            Todo,
            InProgress,
            Done
        }

        public class TaskItem
        {
            public int Id { get; set; }

            [Required, StringLength(200)]
            public string Title { get; set; }

            [StringLength(2000)]
            public string Description { get; set; }

            [DataType(DataType.Date)]
            public DateTime? DueDate { get; set; }

            [Required]
            public WorkStatus Status { get; set; } = WorkStatus.Todo;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        }

    
}
