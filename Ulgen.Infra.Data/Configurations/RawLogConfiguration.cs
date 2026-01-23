using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ulgen.Core.Domain.Entities;
namespace Ulgen.Infra.Data.Configurations
{
    public sealed class RawLogConfiguration : IEntityTypeConfiguration<RawLog>
    {
        public void Configure(EntityTypeBuilder<RawLog> builder)
        {
            builder.ToTable("RawLogs");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CreatedAt)
                .IsRequired();
            builder.Property(x => x.SourceType)
                .HasMaxLength(50)
                .IsRequired();
            builder.Property(x => x.SourcePath)
                .HasMaxLength(1024);
            builder.Property(x => x.RawPayload)
                .IsRequired();
            builder.HasIndex(x => x.CreatedAt);
            builder.HasIndex(x => x.SourceType);
        }
    }
}