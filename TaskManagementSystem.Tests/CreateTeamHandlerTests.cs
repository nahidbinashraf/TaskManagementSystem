using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementSystem.Data;
using TaskManagementSystem.Service.CQRS.Commands;
using TaskManagementSystem.Service.Handlers;

namespace TaskManagementSystem.Tests
{
    public class CreateTeamHandlerTests
    {
        [Fact]
        public async Task Handle_Should_Create_Team_And_Return_Dto()
        {
            var options = new DbContextOptionsBuilder<TaskManagementDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;

            await using var dbContext = new TaskManagementDbContext(options);

            var handler = new CreateTeamHandler(dbContext);
            var command = new CreateTeamCommand(Name: "Test Team", Description: "Test Description");

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(command.Name, result.Name);
            Assert.Equal(command.Description, result.Description);

            var teamInDb = await dbContext.Teams.FirstOrDefaultAsync(t => t.Id == result.Id);
            Assert.NotNull(teamInDb);
            Assert.Equal(command.Name, teamInDb.Name);
        }
    }
}
