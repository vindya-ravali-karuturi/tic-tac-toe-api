using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicTacToe.Application.User;
using TicTacToe.Application.User.Commands;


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

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserDto user)
        {
            var response = await _mediator.Send(new RegisterUserCommand(user));
            return Ok("User registered successfully");
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginUser([FromBody] LoginUserDto user)
        {
            var response = await _mediator.Send(new LoginUserCommand(user));
            return Ok("User Logged in successfully");
        }
    }
}
