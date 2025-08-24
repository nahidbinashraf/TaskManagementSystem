using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Data;
using TaskManagementSystem.Helpers;
using TaskManagementSystem.Models.Common;
using TaskManagementSystem.Models.DTOs;
using TaskManagementSystem.Service.CQRS.Queries;

namespace TaskManagementSystem.Service.Handlers
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDto>
    {
        private readonly TaskManagementDbContext _db;
        public GetUserByIdHandler(TaskManagementDbContext db) => _db = db;
        public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken ct)
        {
            var u = await _db.Users.FindAsync(new object?[] { request.Id }, ct)
                ?? throw new KeyNotFoundException("User not found");
            return u.ToDto();
        }
    }

    public class GetUserByEmailHandler : IRequestHandler<GetUserByEmailQuery, LoginDto>
    {
        private readonly TaskManagementDbContext _db;
        public GetUserByEmailHandler(TaskManagementDbContext db) => _db = db;
        public async Task<LoginDto> Handle(GetUserByEmailQuery request, CancellationToken ct)
        {
            var u = await _db.Users.FirstOrDefaultAsync(x=> x.Email == request.email, ct)
                ?? throw new KeyNotFoundException("User not found");
            return u.ToLoginDto();
        }
    }

    public class ListUsersHandler : IRequestHandler<ListUsersQuery, PagedResult<UserDto>>
    {
        private readonly TaskManagementDbContext _db;
        public ListUsersHandler(TaskManagementDbContext db) => _db = db;

        public async Task<PagedResult<UserDto>> Handle(ListUsersQuery request, CancellationToken ct)
        {
            var q = _db.Users.AsNoTracking();

            var total = await q.CountAsync(ct);
            var itemsQ = q;
            if (!string.IsNullOrWhiteSpace(request.Query.SortBy))
            {
                itemsQ = request.Query.SortBy!.ToLower() switch
                {
                    "fullname" => (request.Query.Desc ? itemsQ.OrderByDescending(x => x.FullName) : itemsQ.OrderBy(x => x.FullName)),
                    "email" => (request.Query.Desc ? itemsQ.OrderByDescending(x => x.Email) : itemsQ.OrderBy(x => x.Email)),
                    _ => itemsQ.OrderBy(x => x.Id)
                };
            }
            else itemsQ = request.Query.Desc ? itemsQ.OrderByDescending(x => x.Id) : itemsQ.OrderBy(x=> x.Id);

            var items = await itemsQ
                .Skip((request.Query.PageNumber - 1) * request.Query.PageSize)
                .Take(request.Query.PageSize)
                .Select(x => x.ToDto())
                .ToListAsync(ct);

            return new PagedResult<UserDto>
            {
                PageNumber = request.Query.PageNumber,
                PageSize = request.Query.PageSize,
                TotalCount = total,
                Items = items
            };
        }
    }

}
