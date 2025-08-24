using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Models.Common;
using TaskManagementSystem.Models.DTOs;
using TaskManagementSystem.Service.CQRS.Commands;
using TaskManagementSystem.Service.CQRS.Queries;

namespace TaskManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TeamsController(IMediator mediator) => _mediator = mediator;

        [HttpPost, Authorize(Roles = "Admin")]
        public async Task<ActionResult<TeamDto>> Create([FromBody] CreateTeamCommand cmd)
            => Ok(await _mediator.Send(cmd));

        [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
        public async Task<ActionResult<TeamDto>> Update(int id, [FromBody] UpdateTeamCommand cmd)
        {
            if (id != cmd.Id) return BadRequest("ID mismatch");
            return Ok(await _mediator.Send(cmd));
        }

        [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteTeamCommand(id));
            return NoContent();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TeamDto>> Get(int id) => Ok(await _mediator.Send(new GetTeamByIdQuery(id)));

        [HttpGet]
        public async Task<ActionResult<PagedResult<TeamDto>>> List([FromQuery] QueryParams q)
            => Ok(await _mediator.Send(new ListTeamsQuery(q)));
    }
}
