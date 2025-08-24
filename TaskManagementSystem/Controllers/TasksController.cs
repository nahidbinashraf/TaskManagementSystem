using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManagementSystem.Models;
using TaskManagementSystem.Models.Common;
using TaskManagementSystem.Models.DTOs;
using TaskManagementSystem.Service.CQRS.Commands;
using TaskManagementSystem.Service.CQRS.Queries;

namespace TaskManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TasksController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<TaskDto>> Create([FromBody] TaskCreateCommand cmd)
            => Ok(await _mediator.Send(cmd));

        [HttpPut("{id:int}")]
        [Authorize]
        public async Task<ActionResult<TaskDto>> Update(int id, [FromBody] TaskUpdateCommand cmd)
        {
            if (id != cmd.Id) return BadRequest("ID mismatch");
            var role = User.FindFirstValue(ClaimTypes.Role) ?? "";
            var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name) ?? "0";
            int.TryParse(sub, out var uid);
            cmd = cmd with { ActingUserId = uid, ActingUserRole = role };
            return Ok(await _mediator.Send(cmd));
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new TaskDeleteCommand(id));
            return NoContent();
        }

        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<ActionResult<TaskDto>> Get(int id) => Ok(await _mediator.Send(new GetTaskByIdQuery(id)));

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<PagedResult<TaskDto>>> List(
            [FromQuery] QueryParams q,
            [FromQuery] TeamTaskStatus? status,
            [FromQuery] int? assignedToUserId,
            [FromQuery] int? teamId,
            [FromQuery] DateTime? dueBefore,
            [FromQuery] DateTime? dueAfter
        )
            => Ok(await _mediator.Send(new ListTasksQuery(q, status, assignedToUserId, teamId, dueBefore, dueAfter)));
    }
}
