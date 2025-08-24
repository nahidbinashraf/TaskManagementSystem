using MediatR;
using TaskManagementSystem.Models;
using TaskManagementSystem.Models.Common;
using TaskManagementSystem.Models.DTOs;

namespace TaskManagementSystem.Service.CQRS.Queries
{
    public record GetTaskByIdQuery(int Id) : IRequest<TaskDto>;
    public record ListTasksQuery(QueryParams Query, TeamTaskStatus? Status, int? AssignedToUserId, int? TeamId, DateTime? DueBefore, DateTime? DueAfter) : IRequest<PagedResult<TaskDto>>;
}
