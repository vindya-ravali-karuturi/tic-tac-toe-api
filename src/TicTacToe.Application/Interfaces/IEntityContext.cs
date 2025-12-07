

using Microsoft.EntityFrameworkCore;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Context
{
    public interface IEntityContext
    {
        DbSet<TicTacToe.Domain.Entities.User> Users { get; set; }
        DbSet<Game> Game { get; set; }
        DbSet<GamePlayer> GamePlayer { get; set; }
        DbSet<GameMove> GameMove { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
