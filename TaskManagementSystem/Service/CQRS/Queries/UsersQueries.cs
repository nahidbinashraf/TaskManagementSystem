using MediatR;
using TaskManagementSystem.Models.Common;
using TaskManagementSystem.Models.DTOs;

namespace TaskManagementSystem.Service.CQRS.Queries
{
    public record GetUserByIdQuery(int Id) : IRequest<UserDto>;
    public record GetUserByEmailQuery(string email) : IRequest<LoginDto>;
    public record ListUsersQuery(QueryParams Query) : IRequest<PagedResult<UserDto>>;
}
