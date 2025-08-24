using TaskManagementSystem.Models.DTOs;
using TaskManagementSystem.Models.Entities;

namespace TaskManagementSystem.Helpers
{
    public static class MappingExtensions
    {
        public static UserDto ToDto(this User u) => new(u.Id, u.FullName, u.Email, u.Role);
        public static LoginDto ToLoginDto(this User u) => new(u.Id, u.FullName, u.Email, u.Role, u.PasswordHash);
        public static TeamDto ToDto(this Team t) => new(t.Id, t.Name, t.Description);
        public static TaskDto ToDto(this Tasks t) => new(t.Id, t.Title, t.Description, t.Status, t.AssignedToUserId, t.CreatedByUserId, t.TeamId, t.DueDate);
    }
}
