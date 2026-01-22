using BenchmarkDotNet.Running;
using Ulgen.Benchmarks;

var summary = BenchmarkRunner.Run<TokenizerBenchmark>();