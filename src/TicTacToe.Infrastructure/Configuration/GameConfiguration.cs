using Microsoft.EntityFrameworkCore;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Infrastructure.Configuration
{
    public class GameConfiguration : IEntityTypeConfiguration<Game>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Game> builder)
        {
            builder.HasKey(g => g.Id);
            builder.Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(g => g.Status)
                .IsRequired();

            builder.HasOne(g => g.CreatedByUser)
                .WithMany(u => u.CreatedGames)
                .HasForeignKey(g => g.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(g => g.CurrentTurnUser)
                .WithMany()
                .HasForeignKey(g => g.CurrentTurnUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(g => g.WinnerUser)
                .WithMany()
                .HasForeignKey(g => g.WinnerUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
