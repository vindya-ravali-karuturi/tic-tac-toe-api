using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using TicTacToe.Application.Context;
using TicTacToe.Domain.Entities;
using TicTacToe.Domain.Interfaces;

namespace TicTacToe.Infrastructure.Context
{
    public class EntityContext : DbContext, IEntityContext
    {
        public EntityContext(DbContextOptions<EntityContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Game> Game { get; set; }
        public DbSet<GamePlayer> GamePlayer { get; set; }
        public DbSet<GameMove> GameMove { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EntityContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            foreach (EntityEntry<IEntity> item in ChangeTracker.Entries<IEntity>())
            {
                DateTimeOffset utcNow = DateTimeOffset.UtcNow;
                switch (item.State)
                {
                    case EntityState.Added:
                        item.Entity.CreatedAt = utcNow;
                        item.Entity.UpdatedAt = utcNow;
                        break;
                    case EntityState.Modified:
                        Entry(item.Entity).Property((IEntity x) => x.CreatedAt).IsModified = false;
                        item.Entity.UpdatedAt = utcNow;
                        break;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
