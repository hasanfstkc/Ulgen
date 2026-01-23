namespace Ulgen.Core.Application.Pipelines.Ingestion.Adapters
{
    public sealed class FileSourceAdapter
    {
        public IEnumerable<string> DiscoverFiles(string path, string pattern)
        {
            if (!Directory.Exists(path)) return Enumerable.Empty<string>();
            return Directory.EnumerateFiles(path, pattern, SearchOption.TopDirectoryOnly);
        }
        public Stream OpenStream(string filePath) 
            => new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
    }
}