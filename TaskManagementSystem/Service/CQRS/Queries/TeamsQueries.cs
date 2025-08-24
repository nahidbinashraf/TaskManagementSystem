using MediatR;
using TaskManagementSystem.Models.Common;
using TaskManagementSystem.Models.DTOs;

namespace TaskManagementSystem.Service.CQRS.Queries
{
    public record GetTeamByIdQuery(int Id) : IRequest<TeamDto>;
    public record ListTeamsQuery(QueryParams Query) : IRequest<PagedResult<TeamDto>>;
}
