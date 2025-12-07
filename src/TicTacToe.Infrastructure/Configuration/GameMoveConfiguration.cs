using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Infrastructure.Configuration
{
    public class GameMoveConfiguration : IEntityTypeConfiguration<GameMove>
    {
        public void Configure(EntityTypeBuilder<GameMove> builder)
        {
            builder.HasKey(gm => gm.Id);

            builder.HasOne(gm => gm.Game)
                .WithMany(g => g.GameMoves)
                .HasForeignKey(gm => gm.GameId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(gm => gm.User)
                .WithMany(u => u.Moves)
                .HasForeignKey(gm => gm.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(gm => gm.Position)
                .IsRequired();

            builder.Property(gm => gm.Symbol)
                .IsRequired();

            builder.HasIndex(m => new { m.GameId, m.Position })
                .IsUnique();
        }
    }
}
