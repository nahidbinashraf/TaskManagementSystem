using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using TaskManagementSystem.Data;
using TaskManagementSystem.Helpers;
using TaskManagementSystem.Models.DTOs;
using TaskManagementSystem.Service;
using TaskManagementSystem.Service.CQRS.Queries;

namespace TaskManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ITokenService _tokens;

        public AuthController(IMediator mediator, ITokenService tokens)
        {
            _mediator = mediator;
            _tokens = tokens;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<object>> Login([FromBody] LoginRequest request)
        {
            var user = await _mediator.Send(new GetUserByEmailQuery(request.Email));
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid credentials" });

            var token = _tokens.CreateToken(user);
            return Ok(new { token });
        }
    }
}
