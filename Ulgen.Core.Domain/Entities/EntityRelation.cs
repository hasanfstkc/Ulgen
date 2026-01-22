using Ulgen.Core.Domain.Entities.Common;

namespace Ulgen.Core.Domain.Entities
{
    public class EntityRelation : BaseEntity
    {
        public Guid SubjectId { get; set; } // İlişkiyi başlatan (Kaynak)
        public Guid ObjectId { get; set; }  // İlişki kurulan (Hedef)
        public required string Predicate { get; set; } // Örn: "Commanded", "LocatedAt"
        public double Reliability { get; set; }
        public virtual Entity Subject { get; set; } = null!;
        public virtual Entity Object { get; set; } = null!;
    }
}