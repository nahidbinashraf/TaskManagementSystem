using MediatR;
using TaskManagementSystem.Models;
using TaskManagementSystem.Models.DTOs;

namespace TaskManagementSystem.Service.CQRS.Commands
{
    public record TaskCreateCommand(string Title, string? Description, TeamTaskStatus Status, int? AssignedToUserId, int CreatedByUserId, int TeamId, DateTime? DueDate) : IRequest<TaskDto>;
    public record TaskUpdateCommand(int Id, string Title, string? Description, TeamTaskStatus Status, int? AssignedToUserId, int TeamId, DateTime? DueDate, int ActingUserId, string ActingUserRole) : IRequest<TaskDto>;
    public record TaskDeleteCommand(int Id) : IRequest;
}
