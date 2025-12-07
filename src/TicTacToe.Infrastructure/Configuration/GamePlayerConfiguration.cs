using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicTacToe.Domain.Entities;
using TicTacToe.Domain.Interfaces;

namespace TicTacToe.Infrastructure.Configuration
{
    public class GamePlayerConfiguration : IEntityTypeConfiguration<GamePlayer>
    {
        public void Configure(EntityTypeBuilder<GamePlayer> builder)
        {
            builder.HasKey(gp => gp.Id);

            builder.HasIndex(gp => new { gp.GameId, gp.Symbol })
                .IsUnique();

            builder.HasOne(gp => gp.Game)
                .WithMany(g => g.GamePlayers)
                .HasForeignKey(gp => gp.GameId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(gp => gp.User)
                .WithMany(u => u.GamePlayers)
                .HasForeignKey(gp => gp.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
