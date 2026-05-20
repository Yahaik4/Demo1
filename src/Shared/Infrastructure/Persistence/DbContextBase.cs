using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using Shared.Contracts.Interfaces;

namespace Shared.Infrastructure.Persistence
{
    public abstract class BaseDbContext : DbContext
    {
        protected BaseDbContext(DbContextOptions options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ConfigureStringColumns(modelBuilder);

            base.OnModelCreating(modelBuilder);
        }

        private static void ConfigureStringColumns(ModelBuilder modelBuilder)
        {
            var stringProperties = modelBuilder
                .Model
                .GetEntityTypes()
                .SelectMany(e => e.GetProperties())
                .Where(p => p.ClrType == typeof(string));

            foreach (var property in stringProperties)
            {
                property.SetColumnType("varchar(100)");
            }
        }

        public override Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            ApplyAuditInformation();

            return base.SaveChangesAsync(cancellationToken);
        }

        public override int SaveChanges()
        {
            ApplyAuditInformation();

            return base.SaveChanges();
        }

        private void ApplyAuditInformation()
        {
            var entries = ChangeTracker
                .Entries<IAuditable>();

            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                        break;

                    case EntityState.Modified:
                        entry.Property(x => x.CreatedAt).IsModified = false;
                        entry.Entity.UpdateDateAt = DateTime.UtcNow;
                        break;
                }
            }
        }
    }
}
