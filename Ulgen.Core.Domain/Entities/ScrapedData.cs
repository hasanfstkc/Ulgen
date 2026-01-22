using Ulgen.Core.Domain.Entities.Common;

namespace Ulgen.Core.Domain.Entities
{
    public class ScrapedData : BaseEntity
    {
        public string Content { get; set; }
        public string SourceUrl { get; set; }
        public string Hash { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public DateTime ScrapedAt { get; set; } = DateTime.UtcNow;
        public bool IsProcessed { get; set; } = false;
        public DateTime? ProcessedAt { get; set; }
    }
}