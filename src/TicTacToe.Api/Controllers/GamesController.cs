using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicTacToe.Application.Games.Commands;
using TicTacToe.Application.Games.Contracts;
using TicTacToe.Application.Games.Queries;

namespace TicTacToe.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GamesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Get Game by Id
        [HttpGet("{gameId}")]
        public async Task<ActionResult<GameDto>> GetGameById(Guid gameId)
        {
            var response = await _mediator.Send(new GetGameByIdQuery(gameId));
            return Ok(response);
        }

        // Create a new Game
        [HttpPost]
        public async Task<ActionResult<GameDto>> CreateGame([FromBody] GameDto game)
        {
            var response = await _mediator.Send(new CreateGameCommand(game));
            return StatusCode(201, response);
        }

        // Get all Games with filtering
        [HttpPost("search")]
        public async Task<ActionResult<List<GameDto>>> GetAllGames([FromBody] GameSearchDto filter)
        {
            var response = await _mediator.Send(new GetGamesQuery(filter));
            return Ok(response);
        }

        // Join a Game
        [HttpPost("{gameId}/join")]
        public async Task<ActionResult<List<GameDto>>> JoinGame([FromBody] Guid userId, Guid gameId)
        {
            var response = await _mediator.Send(new JoinGameCommand(userId, gameId));
            return Ok(response);
        }

        // Make a Move
        [HttpPost("{gameId}/move")]
        public async Task<ActionResult<GameDto>> MakeMove([FromBody] MakeMoveDto moveDto, Guid gameId)
        {
            var response = await _mediator.Send(new MakeMoveCommand(moveDto, gameId));
            return Ok(response);
        }

        // Exit a Game
        [HttpPost("{gameId}/user/{userId}/exit")]
        public async Task<ActionResult<GameDto>> ExitGame(Guid gameId, Guid userId)
        {
            var response = await _mediator.Send(new ExitGameCommand(gameId, userId));
            return Ok(response);
        }
    }
}
