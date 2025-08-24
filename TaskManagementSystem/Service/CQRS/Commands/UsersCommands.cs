using MediatR;
using System.Data;
using TaskManagementSystem.Models;
using TaskManagementSystem.Models.DTOs;

namespace TaskManagementSystem.Service.CQRS.Commands
{
    public record CreateUserCommand(string FullName, string Email, UserRole Role, string Password) : IRequest<UserDto>;
    public record UpdateUserCommand(int Id, string FullName, string Email, UserRole Role) : IRequest<UserDto>;
    public record DeleteUserCommand(int Id) : IRequest;
}
