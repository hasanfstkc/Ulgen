using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ulgen.Core.Domain.Entities;
namespace Ulgen.Infra.Data.Configurations
{
    public class EntityPropertyConfiguration : IEntityTypeConfiguration<EntityProperty>
    {
        public void Configure(EntityTypeBuilder<EntityProperty> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Key)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(p => p.Value)
                   .IsRequired();
            builder.HasIndex(p => p.Key)
                   .HasDatabaseName("IX_Property_Key");
            builder.HasIndex(p => p.Value)
                   .HasMethod("gin")
                   .HasOperators("gin_trgm_ops");
        }
    }
}