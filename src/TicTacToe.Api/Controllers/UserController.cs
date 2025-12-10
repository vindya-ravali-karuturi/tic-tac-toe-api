using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicTacToe.Application.User;
using TicTacToe.Application.User.Commands;
using TicTacToe.Application.User.Contracts;


namespace TicTacToe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // User Registration
        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserDto user)
        {
            var response = await _mediator.Send(new RegisterUserCommand(user));
            return Ok("User registered successfully");
        }

        // User Login
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> LoginUser([FromBody] LoginUserDto user)
        {
            var response = await _mediator.Send(new LoginUserCommand(user));
            return Ok(response);
        }

        // User Logout
        [HttpPost("{userId}/logout")]
        public async Task<ActionResult<bool>> LogoutUser(string userId)
        {
            var response = await _mediator.Send(new LogoutUserCommand(userId));
            return Ok(response);
        }
    }
}
