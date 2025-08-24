using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace TaskManagementSystem.Models.Entities
{
    [Table("User")]
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public string PasswordHash { get; set; } = string.Empty;

        public ICollection<Tasks> AssignedTasks { get; set; } = new List<Tasks>();
        public ICollection<Tasks> CreatedTasks { get; set; } = new List<Tasks>();
    }

}
