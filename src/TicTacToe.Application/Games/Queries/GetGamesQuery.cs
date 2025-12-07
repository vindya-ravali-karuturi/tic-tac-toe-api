using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TicTacToe.Application.Context;
using TicTacToe.Application.Games.Contracts;

namespace TicTacToe.Application.Games.Queries
{
    public record GetGamesQuery(GameSearchDto Search) : IRequest<List<GameDto>>;

    public class GetGamesQueryHandler(IEntityContext context, IMapper mapper) : IRequestHandler<GetGamesQuery, List<GameDto>>
    {
        public async Task<List<GameDto>> Handle(GetGamesQuery request, CancellationToken cancellationToken)
        {
            var query = context.Game.Include(g => g.CreatedByUser)
                .Include(g => g.GamePlayers).ThenInclude(g => g.User)
                .AsNoTracking();

            if (request.Search.statuses != null && request.Search.statuses.Count > 0)
            {
                query = query.Where(g => request.Search.statuses.Contains(g.Status));
            }
            var games = await query.OrderByDescending(g => g.CreatedAt).ToListAsync(cancellationToken);

            return mapper.Map<List<GameDto>>(games);
        }
    }

}
