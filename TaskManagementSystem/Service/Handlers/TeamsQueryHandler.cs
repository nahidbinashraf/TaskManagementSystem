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
    public class GetTeamByIdHandler : IRequestHandler<GetTeamByIdQuery, TeamDto>
    {
        private readonly TaskManagementDbContext _db;
        public GetTeamByIdHandler(TaskManagementDbContext db) => _db = db;
        public async Task<TeamDto> Handle(GetTeamByIdQuery request, CancellationToken ct)
        {
            var t = await _db.Teams.FindAsync(new object?[] { request.Id }, ct)
                ?? throw new KeyNotFoundException("Team not found");
            return t.ToDto();
        }
    }

    public class ListTeamsHandler : IRequestHandler<ListTeamsQuery, PagedResult<TeamDto>>
    {
        private readonly TaskManagementDbContext _db;
        public ListTeamsHandler(TaskManagementDbContext db) => _db = db;

        public async Task<PagedResult<TeamDto>> Handle(ListTeamsQuery request, CancellationToken ct)
        {
            var q = _db.Teams.AsNoTracking();
            var total = await q.CountAsync(ct);

            var itemsQ = q;
            if (!string.IsNullOrWhiteSpace(request.Query.SortBy))
            {
                itemsQ = request.Query.SortBy!.ToLower() switch
                {
                    "name" => (request.Query.Desc ? itemsQ.OrderByDescending(x => x.Name) : itemsQ.OrderBy(x => x.Name)),
                    _ => itemsQ.OrderBy(x => x.Id)
                };
            }
            else itemsQ = request.Query.Desc ? itemsQ.OrderByDescending(x => x.Id) : itemsQ.OrderBy(x => x.Id);

            var items = await itemsQ
                .Skip((request.Query.PageNumber - 1) * request.Query.PageSize)
                .Take(request.Query.PageSize)
                .Select(x => x.ToDto())
                .ToListAsync(ct);

            return new PagedResult<TeamDto>
            {
                PageNumber = request.Query.PageNumber,
                PageSize = request.Query.PageSize,
                TotalCount = total,
                Items = items
            };
        }
    }

}
