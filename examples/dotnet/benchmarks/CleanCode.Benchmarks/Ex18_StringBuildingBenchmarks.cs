using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace CleanCode.Benchmarks;

using After = CleanCode.After.Ex18_ModernPerformance;
using Before = CleanCode.Before.Ex18_ModernPerformance;

/// <summary>CSV export: string concatenation in a loop vs a pre-sized StringBuilder with interpolated appends.</summary>
[MemoryDiagnoser]
public class Ex18CsvExportBenchmarks
{
    private Before.OrderLine[] _before = [];
    private After.OrderLine[] _after = [];

    [Params(10, 1_000)]
    public int Lines { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _before = [.. Enumerable.Range(0, Lines).Select(i => new Before.OrderLine($"SKU-{i}", 9.99m + i, (i % 5) + 1))];
        _after = [.. Enumerable.Range(0, Lines).Select(i => new After.OrderLine($"SKU-{i}", 9.99m + i, (i % 5) + 1))];
    }

    [Benchmark(Baseline = true)]
    public string Before_StringConcatenation() => Before.OrderExports.BuildCsv(_before);

    [Benchmark]
    public string After_StringBuilder() => After.OrderExports.BuildCsv(_after);
}

/// <summary>Formatting and parsing an order reference: temporary strings vs stackalloc/span.</summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class Ex18OrderReferenceBenchmarks
{
    private const string Reference = "ORD-2026-000123";

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Format")]
    public string Before_Format() => Before.OrderExports.FormatOrderReference(2026, 123);

    [Benchmark]
    [BenchmarkCategory("Format")]
    public string After_Format() => After.OrderExports.FormatOrderReference(2026, 123);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Parse")]
    public int Before_Parse_Split() => Before.OrderExports.ParseOrderNumber(Reference);

    [Benchmark]
    [BenchmarkCategory("Parse")]
    public int After_Parse_Span() => After.OrderExports.ParseOrderNumber(Reference);
}
