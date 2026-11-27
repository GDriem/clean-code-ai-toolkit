namespace CleanCode.Before.Ex03_Kiss;

// SMELL: a generic, configurable "rule engine" for a business rule that fits in one line.
public class ShippingRuleEngine
{
    private readonly Dictionary<string, (int Priority, Func<Dictionary<string, object>, bool> Rule)> _rules = new();

    public ShippingRuleEngine()
    {
        // SMELL: stringly-typed context with boxing and casts; typos only fail at runtime.
        _rules["threshold"] = (2, ctx => (decimal)ctx["subtotal"] >= (decimal)ctx["threshold"]);
        _rules["premium"] = (1, ctx => (bool)ctx["isPremium"]);
    }

    public decimal ShippingFee(decimal subtotal, bool isPremium)
    {
        var context = new Dictionary<string, object>
        {
            ["subtotal"] = subtotal,
            ["threshold"] = 50m,
            ["isPremium"] = isPremium,
        };

        // SMELL: clever pipeline (sort + project + fold) that hides a plain OR.
        var isFree = _rules.Values
            .OrderBy(r => r.Priority)
            .Select(r => r.Rule(context))
            .Aggregate(false, (acc, next) => acc || next);

        return isFree ? 0m : 4.99m;
    }
}
