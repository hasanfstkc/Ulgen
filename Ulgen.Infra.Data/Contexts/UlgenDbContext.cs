using Microsoft.EntityFrameworkCore;
using Ulgen.Core.Domain.Entities;
using Ulgen.Core.Domain.Entities.Common;

namespace Ulgen.Infra.Data.Contexts
{
    public class UlgenDbContext : DbContext
    {
        public UlgenDbContext(DbContextOptions<UlgenDbContext> options) : base(options) { }
        public DbSet<Entity> Entities { get; set; }
        public DbSet<EntityProperty> EntityProperties { get; set; }
        public DbSet<EntityRelation> EntityRelations { get; set; }
        public DbSet<ScrapedData> ScrapedDatas { get; set; }
        public DbSet<RawLog> RawLogs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("pg_trgm");
            modelBuilder.HasPostgresExtension("btree_gin");
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(UlgenDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));
            foreach (var entry in entries)
            {
                var entity = (BaseEntity)entry.Entity;
                if (entry.State == EntityState.Modified) entity.UpdatedAt = DateTime.UtcNow.AddHours(3);
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}