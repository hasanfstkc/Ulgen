using Ulgen.Core.Domain.Entities.Common;
namespace Ulgen.Core.Domain.Entities
{
    public class Entity : BaseEntity
    {
        public required string EntityType { get; set; }
        public double Reliability { get; set; }
        public virtual ICollection<EntityProperty> Properties { get; set; } = new List<EntityProperty>();
        public virtual ICollection<EntityRelation> OutgoingRelations { get; set; } = new List<EntityRelation>(); // Subject olduğu ilişkiler
        public virtual ICollection<EntityRelation> IncomingRelations { get; set; } = new List<EntityRelation>(); // Object olduğu ilişkiler
    }
}