using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ulgen.Core.Domain.Entities;
namespace Ulgen.Infra.Data.Configurations
{
    public class ScrapedDataConfiguration : IEntityTypeConfiguration<ScrapedData>
    {
        public void Configure(EntityTypeBuilder<ScrapedData> builder)
        {
            builder.ToTable("ScrapedData");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Hash)
                .IsRequired()
                .HasMaxLength(64);
            builder.HasIndex(x => x.Hash)
                .IsUnique();
            builder.Property(x => x.SourceUrl)
                .IsRequired()
                .HasMaxLength(2048);
            builder.Property(x => x.Title)
                .HasMaxLength(500);
            builder.Property(x => x.Content)
                .IsRequired()
                .HasColumnType("text");
            builder.Property(x => x.Author)
                .HasMaxLength(200);
            builder.Property(x => x.ScrapedAt)
                .IsRequired();
        }
    }
}