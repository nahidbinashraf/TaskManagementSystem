using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using TaskManagementSystem.Data;
using TaskManagementSystem.Helpers;
using TaskManagementSystem.Models.DTOs;
using TaskManagementSystem.Models.Entities;
using TaskManagementSystem.Service.CQRS.Commands;

namespace TaskManagementSystem.Service.Handlers
{
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly TaskManagementDbContext _db;
        public CreateUserHandler(TaskManagementDbContext db) => _db = db;

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken ct)
        {
            if (await _db.Users.AnyAsync(u => u.Email == request.Email, ct))
                throw new InvalidOperationException("Email already exists");

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                Role = request.Role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);
            return user.ToDto();
        }
    }

    public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, UserDto>
    {
        private readonly TaskManagementDbContext _db;
        public UpdateUserHandler(TaskManagementDbContext db) => _db = db;

        public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken ct)
        {
            var user = await _db.Users.FindAsync(new object?[] { request.Id }, ct)
                ?? throw new KeyNotFoundException("User not found");
            user.FullName = request.FullName;
            user.Email = request.Email;
            user.Role = request.Role;
            await _db.SaveChangesAsync(ct);
            return user.ToDto();
        }
    }

    public class DeleteUserHandler : IRequestHandler<DeleteUserCommand>
    {
        private readonly TaskManagementDbContext _db;
        public DeleteUserHandler(TaskManagementDbContext db) => _db = db;

        public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken ct)
        {
            var user = await _db.Users.FindAsync(new object?[] { request.Id }, ct)
                ?? throw new KeyNotFoundException("User not found");
            _db.Users.Remove(user);
            await _db.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }
}
