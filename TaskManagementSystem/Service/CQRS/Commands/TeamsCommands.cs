using MediatR;
using TaskManagementSystem.Models.DTOs;

namespace TaskManagementSystem.Service.CQRS.Commands
{
    public record CreateTeamCommand(string Name, string? Description) : IRequest<TeamDto>;
    public record UpdateTeamCommand(int Id, string Name, string? Description) : IRequest<TeamDto>;
    public record DeleteTeamCommand(int Id) : IRequest;
}
