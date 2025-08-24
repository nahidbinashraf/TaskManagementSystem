using System.Data;

namespace TaskManagementSystem.Models.DTOs
{
    public record TaskDto(int Id, string Title, string? Description, TeamTaskStatus Status, int? AssignedToUserId, int CreatedByUserId, int TeamId, DateTime? DueDate);

}
