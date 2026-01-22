using System.Text.Json;
namespace Ulgen.Core.Application.Common.Models
{
    public record ErrorDetails(int StatusCode, string Message)
    {
        public override string ToString() => JsonSerializer.Serialize(this);
    }
}