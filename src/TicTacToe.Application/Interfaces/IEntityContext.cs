

using Microsoft.EntityFrameworkCore;

namespace TicTacToe.Application.Context
{
    public interface IEntityContext
    {
        DbSet<TicTacToe.Domain.Entities.User> Users { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
