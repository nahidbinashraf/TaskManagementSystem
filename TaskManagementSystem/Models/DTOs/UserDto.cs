using System.Data;

namespace TaskManagementSystem.Models.DTOs
{
    public record UserDto(int Id, string FullName, string Email, UserRole Role);
}
