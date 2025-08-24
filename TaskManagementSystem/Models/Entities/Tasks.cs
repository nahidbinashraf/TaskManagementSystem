using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace TaskManagementSystem.Models.Entities
{
    [Table("Task")]
    public class Tasks
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TeamTaskStatus Status { get; set; } = TeamTaskStatus.Todo;
        public int? AssignedToUserId { get; set; }
        public User? AssignedTo { get; set; }
        public int CreatedByUserId { get; set; }
        public User? CreatedBy { get; set; }
        public int TeamId { get; set; }
        public Team? Team { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
