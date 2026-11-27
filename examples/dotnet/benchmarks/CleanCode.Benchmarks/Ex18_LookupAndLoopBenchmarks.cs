using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace CleanCode.Benchmarks;

using After = CleanCode.After.Ex18_ModernPerformance;
using Before = CleanCode.Before.Ex18_ModernPerformance;

/// <summary>Read-only lookup table: Dictionary vs FrozenDictionary (lookup cost only; build cost is excluded).</summary>
[MemoryDiagnoser]
public class Ex18TaxLookupBenchmarks
{
    private static readonly string[] Countries = ["ES", "pt", "FR", "DE", "it", "NL", "US", "IE"];

    [Benchmark(Baseline = true, OperationsPerInvoke = 8)]
    public decimal Before_Dictionary()
    {
        var sum = 0m;
        foreach (var country in Countries)
        {
            sum += Before.TaxRates.For(country);
        }

        return sum;
    }

    [Benchmark(OperationsPerInvoke = 8)]
    public decimal After_FrozenDictionary()
    {
        var sum = 0m;
        foreach (var country in Countries)
        {
            sum += After.TaxRates.For(country);
        }

        return sum;
    }
}

/// <summary>LINQ Where+Sum vs a for loop, and List growth vs collection expression with(capacity:).</summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class Ex18LoopAndCollectionBenchmarks
{
    private Before.OrderLine[] _before = [];
    private After.OrderLine[] _after = [];

    [Params(100)]
    public int Lines { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _before = [.. Enumerable.Range(0, Lines).Select(i => new Before.OrderLine($"SKU-{i}", 9.99m, i % 7))];
        _after = [.. Enumerable.Range(0, Lines).Select(i => new After.OrderLine($"SKU-{i}", 9.99m, i % 7))];
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Sum")]
    public decimal Before_Sum_Linq() => Before.OrderMath.SumPaidLines(_before);

    [Benchmark]
    [BenchmarkCategory("Sum")]
    public decimal After_Sum_Loop() => After.OrderMath.SumPaidLines(_after);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("List")]
    public List<string> Before_List_Growing() => Before.OrderMath.SkusOf(_before);

    [Benchmark]
    [BenchmarkCategory("List")]
    public List<string> After_List_WithCapacity() => After.OrderMath.SkusOf(_after);
}
