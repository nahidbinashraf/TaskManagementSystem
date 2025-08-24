using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using TaskManagementSystem.Data;
using TaskManagementSystem.Helpers;
using TaskManagementSystem.Models.DTOs;
using TaskManagementSystem.Service.CQRS.Commands;

namespace TaskManagementSystem.Service.Handlers
{
    public class TaskCreateHandler : IRequestHandler<TaskCreateCommand, TaskDto>
    {
        private readonly TaskManagementDbContext _db;
        public TaskCreateHandler(TaskManagementDbContext db) => _db = db;
        public async Task<TaskDto> Handle(TaskCreateCommand request, CancellationToken ct)
        {

            var teamExists = await _db.Teams.AnyAsync(t => t.Id == request.TeamId, ct);
            if (!teamExists) throw new InvalidOperationException("Team not found");
            var creatorExists = await _db.Users.AnyAsync(u => u.Id == request.CreatedByUserId, ct);
            if (!creatorExists) throw new InvalidOperationException("Creator not found");
            if (request.AssignedToUserId.HasValue && !await _db.Users.AnyAsync(u => u.Id == request.AssignedToUserId.Value, ct))
                throw new InvalidOperationException("Assigned user not found");

            var task = new Models.Entities.Tasks
            {
                Title = request.Title,
                Description = request.Description,
                Status = request.Status,
                AssignedToUserId = request.AssignedToUserId,
                CreatedByUserId = request.CreatedByUserId,
                TeamId = request.TeamId,
                DueDate = request.DueDate
            };
            _db.Tasks.Add(task);
            await _db.SaveChangesAsync(ct);
            return task.ToDto();
        }
    }

    public class TaskUpdateHandler : IRequestHandler<TaskUpdateCommand, TaskDto>
    {
        private readonly TaskManagementDbContext _db;
        public TaskUpdateHandler(TaskManagementDbContext db) => _db = db;
        public async Task<TaskDto> Handle(TaskUpdateCommand request, CancellationToken ct)
        {
            var task = await _db.Tasks.FindAsync(new object?[] { request.Id }, ct)
                ?? throw new KeyNotFoundException("Task not found");

            if (request.ActingUserRole.Equals("Employee", StringComparison.OrdinalIgnoreCase))
            {
                if (task.AssignedToUserId != request.ActingUserId)
                    throw new UnauthorizedAccessException("Employees can only update their own tasks.");
            
                task.Status = request.Status;
                await _db.SaveChangesAsync(ct);
                return task.ToDto();
            }

            task.Title = request.Title;
            task.Description = request.Description;
            task.Status = request.Status;
            task.AssignedToUserId = request.AssignedToUserId;
            task.TeamId = request.TeamId;
            task.DueDate = request.DueDate;

            await _db.SaveChangesAsync(ct);
            return task.ToDto();
        }
    }

    public class TaskDeleteHandler : IRequestHandler<TaskDeleteCommand>
    {
        private readonly TaskManagementDbContext _db;
        public TaskDeleteHandler(TaskManagementDbContext db) => _db = db;
        public async Task<Unit> Handle(TaskDeleteCommand request, CancellationToken ct)
        {
            var task = await _db.Tasks.FindAsync(new object?[] { request.Id }, ct)
                ?? throw new KeyNotFoundException("Task not found");
            _db.Tasks.Remove(task);
            await _db.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }
}
