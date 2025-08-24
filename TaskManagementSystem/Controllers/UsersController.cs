using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Models.Common;
using TaskManagementSystem.Models.DTOs;
using TaskManagementSystem.Service.CQRS.Commands;
using TaskManagementSystem.Service.CQRS.Queries;

namespace TaskManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UsersController(IMediator mediator) => _mediator = mediator;

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserDto>> Get(int id) => Ok(await _mediator.Send(new GetUserByIdQuery(id)));

        [HttpGet]
        public async Task<ActionResult<PagedResult<UserDto>>> List([FromQuery] QueryParams q)
            => Ok(await _mediator.Send(new ListUsersQuery(q)));

        [HttpPost]
        public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserCommand cmd)
            => Ok(await _mediator.Send(cmd));

        [HttpPut("{id:int}")]
        public async Task<ActionResult<UserDto>> Update(int id, [FromBody] UpdateUserCommand cmd)
        {
            if (id != cmd.Id) return BadRequest("ID mismatch");
            return Ok(await _mediator.Send(cmd));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteUserCommand(id));
            return NoContent();
        }
    }
}
