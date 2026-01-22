using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ulgen.Core.Domain.Entities;
namespace Ulgen.Infra.Data.Configurations
{
    public class EntityRelationConfiguration : IEntityTypeConfiguration<EntityRelation>
    {
        public void Configure(EntityTypeBuilder<EntityRelation> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Predicate)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.HasIndex(r => new { r.SubjectId, r.Predicate })
                   .HasDatabaseName("IX_Rel_Subject_Predicate");
            builder.HasIndex(r => new { r.ObjectId, r.Predicate })
                   .HasDatabaseName("IX_Rel_Object_Predicate");
            builder.HasOne(r => r.Subject)
                   .WithMany(e => e.OutgoingRelations)
                   .HasForeignKey(r => r.SubjectId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(r => r.Object)
                   .WithMany(e => e.IncomingRelations)
                   .HasForeignKey(r => r.ObjectId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}