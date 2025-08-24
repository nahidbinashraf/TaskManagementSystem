using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using TaskManagementSystem.Data;
using TaskManagementSystem.Helpers;
using TaskManagementSystem.Models.Common;
using TaskManagementSystem.Models.DTOs;
using TaskManagementSystem.Service.CQRS.Queries;

namespace TaskManagementSystem.Service.Handlers
{
    public class GetTaskByIdHandler : IRequestHandler<GetTaskByIdQuery, TaskDto>
    {
        private readonly TaskManagementDbContext _db;
        public GetTaskByIdHandler(TaskManagementDbContext db) => _db = db;
        public async Task<TaskDto> Handle(GetTaskByIdQuery request, CancellationToken ct)
        {
            var t = await _db.Tasks.FindAsync(new object?[] { request.Id }, ct)
                ?? throw new KeyNotFoundException("Task not found");
            return t.ToDto();
        }
    }

    public class ListTasksHandler : IRequestHandler<ListTasksQuery, PagedResult<TaskDto>>
    {
        private readonly TaskManagementDbContext _db;
        public ListTasksHandler(TaskManagementDbContext db) => _db = db;

        public async Task<PagedResult<TaskDto>> Handle(ListTasksQuery request, CancellationToken ct)
        {
            var q = _db.Tasks.AsNoTracking().AsQueryable();

            if (request.Status.HasValue) q = q.Where(x => x.Status == request.Status.Value);
            if (request.AssignedToUserId.HasValue) q = q.Where(x => x.AssignedToUserId == request.AssignedToUserId);
            if (request.TeamId.HasValue) q = q.Where(x => x.TeamId == request.TeamId);
            if (request.DueBefore.HasValue) q = q.Where(x => x.DueDate != null && x.DueDate <= request.DueBefore);
            if (request.DueAfter.HasValue) q = q.Where(x => x.DueDate != null && x.DueDate >= request.DueAfter);

            var total = await q.CountAsync(ct);

            if (!string.IsNullOrWhiteSpace(request.Query.SortBy))
            {
                var s = request.Query.SortBy!.ToLower();
                q = (s, request.Query.Desc) switch
                {
                    ("title", true) => q.OrderByDescending(x => x.Title),
                    ("title", false) => q.OrderBy(x => x.Title),
                    ("status", true) => q.OrderByDescending(x => x.Status),
                    ("status", false) => q.OrderBy(x => x.Status),
                    ("duedate", true) => q.OrderByDescending(x => x.DueDate),
                    ("duedate", false) => q.OrderBy(x => x.DueDate),
                    _ => q.OrderBy(x => x.Id)
                };
            }
            else q = q.OrderBy(x => x.Id);

            var items = await q
                .Skip((request.Query.PageNumber - 1) * request.Query.PageSize)
                .Take(request.Query.PageSize)
                .Select(x => x.ToDto())
                .ToListAsync(ct);

            return new PagedResult<TaskDto>
            {
                PageNumber = request.Query.PageNumber,
                PageSize = request.Query.PageSize,
                TotalCount = total,
                Items = items
            };
        }
    }
}
