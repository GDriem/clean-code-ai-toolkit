namespace CleanCode.Before.Ex18_ModernPerformance;

public static class TaxRates
{
    // Not wrong at all: a Dictionary is a fine default. It is the baseline for the FrozenDictionary comparison,
    // because this table is built once at startup and then only read, millions of times.
    private static readonly Dictionary<string, decimal> Rates = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ES"] = 0.21m, ["PT"] = 0.23m, ["FR"] = 0.20m, ["DE"] = 0.19m, ["IT"] = 0.22m,
        ["NL"] = 0.21m, ["BE"] = 0.21m, ["IE"] = 0.23m, ["AT"] = 0.20m, ["PL"] = 0.23m,
    };

    public static decimal For(string countryCode) => Rates.TryGetValue(countryCode, out var rate) ? rate : 0m;
}
