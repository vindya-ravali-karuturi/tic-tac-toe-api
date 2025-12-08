using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Net;
using TicTacToe.Application.Games.Contracts;
using TicTacToe.Application.Interfaces;
using TicTacToe.Domain.Entities;
using TicTacToe.Infrastructure.Context;
using TicTacToe.Tests.Extensions;
using Xunit;

namespace TicTacToe.Tests.Controller.GameControllerTests
{
    public class MakeMoveControllerTests : ControllerTest
    {
        private readonly Mock<IHubNotifier> _hubNotifierMock;

        public MakeMoveControllerTests(TestWebApplicationFactory factory) : base(factory)
        {
            _hubNotifierMock = new Mock<IHubNotifier>();
        }

        private string AddGameWithTwoPlayers(EntityContext context, out Guid player1Id, out Guid player2Id)
        {
            var player1 = new User()
            {
                Id = Guid.NewGuid(),
                FirstName = "Player",
                LastName = "One",
                Email = "t@t.com",
                Password = "password"
            };
            context.Users.Add(player1);
            var player2 = new User()
            {
                Id = Guid.NewGuid(),
                FirstName = "Player",
                LastName = "Two",
                Email = "t@t2.com",
                Password = "password"
            };
            context.Users.Add(player2);

            player1Id = player1.Id;
            player2Id = player2.Id;

            var game = new Game
            {
                Id = Guid.NewGuid(),
                Status = GameStatus.InProgress,
                Name = "Test Game",
                CurrentTurnUserId = player1Id,
                GamePlayers = new[]
                {
                    new GamePlayer { UserId = player1Id, Symbol = Symbol.X },
                    new GamePlayer { UserId = player2Id, Symbol = Symbol.O }
                }
            };

            context.Game.Add(game);
            context.SaveChanges();

            return game.Id.ToString();
        }

        private void AddMoves(EntityContext context, Symbol?[] board, Guid gameId)
        {
            var game = context.Game.Include(g => g.GamePlayers).First(g => g.Id == gameId);
            for (int i = 0; i < board.Length; i++)
            {
                if (board[i] != null)
                {
                    context.GameMove.Add(new GameMove
                    {
                        GameId = gameId,
                        UserId = game.GamePlayers.First(p => p.Symbol == board[i]).UserId,
                        Position = i,
                        Symbol = board[i].Value
                    });
                }
            }
            context.SaveChanges();
        }

        [Fact]
        public async Task MakeMove_Success()
        {
            var context = CreateContext();
            var client = CreateClient();

            var gameId = AddGameWithTwoPlayers(context, out var player1, out var player2);

            var moveRequest = new MakeMoveDto
            {
                PlayerId = player1,
                Position = 0
            };

            var response = await client.PostAsync($"/api/games/{gameId}/move", moveRequest.AsJsonContent());

            response.EnsureSuccessStatusCode();

            var game = context.Game.AsNoTracking().FirstOrDefault(g => g.Id == Guid.Parse(gameId));
            context.GameMove.Any(m => m.GameId == game.Id && m.UserId == player1 && m.Position == 0).Should().BeTrue();
            game.CurrentTurnUserId.Should().Be(player2);

            var users = game.GamePlayers.Select(p => p.UserId.ToString()).ToArray();
        }

        [Fact]
        public async Task MakeMove_Failure_NotYourTurn()
        {
            var context = CreateContext();
            var client = CreateClient();
            var gameId = AddGameWithTwoPlayers(context, out var player1, out var player2);

            var moveRequest = new MakeMoveDto
            {
                PlayerId = player2,
                Position = 0
            };

            var response = await client.PostAsync($"/api/games/{gameId}/move", moveRequest.AsJsonContent());

            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task MakeMove_Failure_PositionAlreadyTaken()
        {
            var context = CreateContext();
            var client = CreateClient();
            var gameId = AddGameWithTwoPlayers(context, out var player1, out var player2);

            context.GameMove.Add(new GameMove
            {
                GameId = Guid.Parse(gameId),
                UserId = player1,
                Position = 0,
                Symbol = Symbol.X
            });
            context.SaveChanges();

            var moveRequest = new MakeMoveDto
            {
                PlayerId = player1,
                Position = 0
            };

            var response = await client.PostAsync($"/api/games/{gameId}/move", moveRequest.AsJsonContent());

            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task MakeMove_Failure_GameEnded()
        {
            var context = CreateContext();
            var client = CreateClient();

            var gameId = AddGameWithTwoPlayers(context, out var player1, out var player2);

            // Mark game as completed
            var game = context.Game.Find(Guid.Parse(gameId));
            game.Status = GameStatus.Completed;
            context.SaveChanges();

            var moveRequest = new MakeMoveDto
            {
                PlayerId = player1,
                Position = 0
            };

            var response = await client.PostAsync($"/api/games/{gameId}/move", moveRequest.AsJsonContent());

            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Theory]
        [MemberData(nameof(GameBoards))]
        public async Task MakeMove_Success_GameEndedWithPlayerWinORDraw(Symbol?[] board, int insertIndex, Symbol symbol, Symbol? expectedWinner)
        {
            var context = CreateContext();
            var client = CreateClient();

            var gameId = AddGameWithTwoPlayers(context, out var player1, out var player2);
            AddMoves(context, board, Guid.Parse(gameId));
            var game = context.Game.Include(g => g.GamePlayers).First(g => g.Id == Guid.Parse(gameId));
            var winnerId = expectedWinner != null ? game.GamePlayers.FirstOrDefault(p => p.Symbol == expectedWinner)?.UserId : null;

            var playerId = game.GamePlayers.First(p => p.Symbol == symbol).UserId;
            game.CurrentTurnUserId = playerId;
            context.SaveChanges();

            var moveRequest = new MakeMoveDto
            {
                PlayerId = playerId,
                Position = insertIndex
            };

            var response = await client.PostAsync($"/api/games/{gameId}/move", moveRequest.AsJsonContent());
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var updatedGame = context.Game.Include(g => g.GamePlayers).AsNoTracking().First(g => g.Id == Guid.Parse(gameId));
            updatedGame.Status.Should().Be(GameStatus.Completed);
            updatedGame.WinnerUserId.Should().Be(winnerId);

        }

        public static IEnumerable<object[]> GameBoards =>
            new List<object[]>
            {
                new object[]
                {
                    new Symbol?[] { Symbol.X, Symbol.X, null, null, null, null, null, null, null },
                    2,
                    Symbol.X,
                    Symbol.X
                },
                new object[]
                {
                    new Symbol?[] { Symbol.O, Symbol.O, null, Symbol.O, null, null, null, null, null, },
                    2,
                    Symbol.O,
                    Symbol.O
                },
                new object[]
                {
                    new Symbol?[] { Symbol.X, Symbol.O, null, Symbol.O, Symbol.X, Symbol.O, Symbol.X, Symbol.O, Symbol.X },
                    2,
                    Symbol.X,
                    Symbol.X
                },
                new object[]
                {
                    new Symbol?[] { Symbol.O, Symbol.X, Symbol.O, Symbol.X, Symbol.X, Symbol.O, Symbol.O, Symbol.O, null },
                    8,
                    Symbol.X,
                    null
                }
            };


    }
}
