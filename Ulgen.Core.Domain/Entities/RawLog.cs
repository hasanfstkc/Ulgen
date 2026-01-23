using Ulgen.Core.Domain.Entities.Common;
namespace Ulgen.Core.Domain.Entities
{
    public class RawLog : BaseEntity
    {
        public string SourceType { get; set; }
        public string SourcePath { get; set; }
        public byte[] RawPayload { get; set; }
    }
}