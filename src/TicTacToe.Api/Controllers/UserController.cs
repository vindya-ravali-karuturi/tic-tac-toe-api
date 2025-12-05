using MediatR;
using Microsoft.AspNetCore.Mvc;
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
        public async Task<IActionResult> RegisterUser()
        {
            var response = await _mediator.Send(new RegisterUserCommand());
            return Ok("User registered successfully");
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginUser()
        {
            var response = await _mediator.Send(new RegisterUserCommand());
            return Ok("User Logged in successfully");
        }
    }
}
