using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicTacToe.Application.Context;
using TicTacToe.Application.Exceptions;
using TicTacToe.Application.Games.Contracts;

namespace TicTacToe.Application.Games.Queries
{
    public record GetGameByIdQuery(Guid GameId): IRequest<GameDto>;

    public class GetGameByIdQueryHandler(IEntityContext context, IMapper mapper) : IRequestHandler<GetGameByIdQuery, GameDto>
    {
        public async Task<GameDto> Handle(GetGameByIdQuery request, CancellationToken cancellationToken)
        {
            var game = await context.Game
                .Include(g => g.CreatedByUser)
                .Include(g => g.GamePlayers).ThenInclude(g => g.User)
                .Include(g => g.GameMoves)
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == request.GameId, cancellationToken);

            if(game == null)
            {
                throw new EntityNotFoundException(nameof(Domain.Entities.Game), request.GameId.ToString());
            }

            return mapper.Map<GameDto>(game);
        }
    }
}
