using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Reflection;
using Ulgen.Core.Application.Services;
namespace Ulgen.Benchmarks;
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class TokenizerBenchmark
{
    private static string _bigData;
    private static ReadOnlyMemory<char> _memoryData;
    private readonly FastTokenizer _fastTokenizer = new();

    [GlobalSetup]
    public void Setup()
    {
        var assembly = Assembly.GetExecutingAssembly();
        string resourceName = "Ulgen.Benchmarks.test_metin.txt";
        using Stream stream = assembly.GetManifestResourceStream(resourceName) ?? throw new Exception($"Resource bulunamadı: {resourceName}");
        using StreamReader reader = new StreamReader(stream);
        _bigData = reader.ReadToEnd();
        _memoryData = _bigData.AsMemory();
    }
    [Benchmark(Baseline = true)]
    public int StandardSplit_WithNGrams()
    {
        var words = _bigData.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int count = 0;
        for (int n = 1; n <= 3; n++)
        {
            for (int i = 0; i <= words.Length - n; i++)
            {
                var ngram = string.Join(" ", words.Skip(i).Take(n));
                count++;
            }
        }
        return count;
    }

    [Benchmark]
    public int FastTokenizer_NGrams()
    {
        int count = 0;
        foreach (var ngram in _fastTokenizer.GetNGrams(_memoryData, 3))
        {
            count++;
        }
        return count;
    }
}