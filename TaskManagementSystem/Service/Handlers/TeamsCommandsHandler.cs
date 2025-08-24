using MediatR;
using System;
using TaskManagementSystem.Data;
using TaskManagementSystem.Helpers;
using TaskManagementSystem.Models.DTOs;
using TaskManagementSystem.Models.Entities;
using TaskManagementSystem.Service.CQRS.Commands;

namespace TaskManagementSystem.Service.Handlers
{
    public class CreateTeamHandler : IRequestHandler<CreateTeamCommand, TeamDto>
    {
        private readonly TaskManagementDbContext _db;
        public CreateTeamHandler(TaskManagementDbContext db) => _db = db;
        public async Task<TeamDto> Handle(CreateTeamCommand request, CancellationToken ct)
        {
            var team = new Team { Name = request.Name, Description = request.Description };
            _db.Teams.Add(team);
            await _db.SaveChangesAsync(ct);
            return team.ToDto();
        }
    }

    public class UpdateTeamHandler : IRequestHandler<UpdateTeamCommand, TeamDto>
    {
        private readonly TaskManagementDbContext _db;
        public UpdateTeamHandler(TaskManagementDbContext db) => _db = db;
        public async Task<TeamDto> Handle(UpdateTeamCommand request, CancellationToken ct)
        {
            var team = await _db.Teams.FindAsync(new object?[] { request.Id }, ct)
                ?? throw new KeyNotFoundException("Team not found");
            team.Name = request.Name;
            team.Description = request.Description;
            await _db.SaveChangesAsync(ct);
            return team.ToDto();
        }
    }

    public class DeleteTeamHandler : IRequestHandler<DeleteTeamCommand>
    {
        private readonly TaskManagementDbContext _db;
        public DeleteTeamHandler(TaskManagementDbContext db) => _db = db;
        public async Task<Unit> Handle(DeleteTeamCommand request, CancellationToken ct)
        {
            var team = await _db.Teams.FindAsync(new object?[] { request.Id }, ct)
                ?? throw new KeyNotFoundException("Team not found");
            _db.Teams.Remove(team);
            await _db.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }

}
