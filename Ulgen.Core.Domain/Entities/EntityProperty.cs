using Ulgen.Core.Domain.Entities.Common;
namespace Ulgen.Core.Domain.Entities
{
    public class EntityProperty : BaseEntity
    {
        public Guid EntityId { get; set; }
        public required string Key { get; set; }
        public required string Value { get; set; }
        public string? Source { get; set; }
        public double Reliability { get; set; }
        public virtual Entity Entity { get; set; } = null!;
    }
}