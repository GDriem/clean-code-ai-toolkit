using System.Collections.Frozen;

namespace CleanCode.After.Ex18_ModernPerformance;

public static class TaxRates
{
    // FrozenDictionary: more expensive to BUILD, faster to READ. A good fit for a table built once
    // at startup and read on every request. For data that changes, keep Dictionary/ConcurrentDictionary.
    private static readonly FrozenDictionary<string, decimal> Rates = new Dictionary<string, decimal>
    {
        ["ES"] = 0.21m,
        ["PT"] = 0.23m,
        ["FR"] = 0.20m,
        ["DE"] = 0.19m,
        ["IT"] = 0.22m,
        ["NL"] = 0.21m,
        ["BE"] = 0.21m,
        ["IE"] = 0.23m,
        ["AT"] = 0.20m,
        ["PL"] = 0.23m,
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    public static decimal For(string countryCode) => Rates.GetValueOrDefault(countryCode);
}
