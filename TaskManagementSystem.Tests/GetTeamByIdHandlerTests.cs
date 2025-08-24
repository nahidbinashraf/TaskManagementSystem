using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementSystem.Data;
using TaskManagementSystem.Models.Entities;
using TaskManagementSystem.Service.CQRS.Queries;
using TaskManagementSystem.Service.Handlers;

namespace TaskManagementSystem.Tests
{
    public class GetTeamByIdHandlerTests
    {
        [Fact]
        public async Task Handle_Should_Throw_KeyNotFoundException_When_Team_Not_Exists()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<TaskManagementDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_GetTeam_NotFound")
                .Options;

            await using var dbContext = new TaskManagementDbContext(options);

            var handler = new GetTeamByIdHandler(dbContext);
            var query = new GetTeamByIdQuery(999);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(query, CancellationToken.None));
        }
    }

}
