using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ulgen.Core.Domain.Entities;
namespace Ulgen.Infra.Data.Configurations
{
    public class EntityConfiguration : IEntityTypeConfiguration<Entity>
    {
        public void Configure(EntityTypeBuilder<Entity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.EntityType)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.HasIndex(e => e.EntityType)
                   .HasDatabaseName("IX_Entity_Type");
            builder.HasIndex(e => e.Reliability)
                   .HasDatabaseName("IX_Entity_Reliability");
            builder.HasMany(e => e.Properties)
                   .WithOne(p => p.Entity)
                   .HasForeignKey(p => p.EntityId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}