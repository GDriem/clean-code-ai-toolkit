namespace CleanCode.Before.Ex11_BoyScoutRule;

// Scenario: a developer must add "free shipping for orders over 150". The file they touch
// looks like this. The Boy Scout Rule asks: leave it a little cleaner than you found it.
public class InvoiceCalculator
{
    // SMELL: commented-out code nobody dares to delete ("just in case").
    // public decimal OldCalc(List<(string, decimal, int)> l) { return l.Sum(x => x.Item2 * x.Item3) * 1.18m; }

    // SMELL: cryptic names (l, c, t, s), tuple with anonymous Item1/Item2/Item3.
    public decimal Calc(List<(string, decimal, int)> l, string c)
    {
        decimal t = 0;
        for (int i = 0; i < l.Count; i++)
        {
            t = t + l[i].Item2 * l[i].Item3;
        }

        // SMELL: magic numbers. What is 100? What is 0.05?
        if (t > 100)
        {
            t = t - t * 0.05m;
        }

        // SMELL: country codes compared with == and a long if/else chain.
        if (c == "ES")
        {
            t = t * 1.21m;
        }
        else if (c == "PT")
        {
            t = t * 1.23m;
        }
        else if (c == "FR")
        {
            t = t * 1.20m;
        }
        else
        {
            t = t * 1.0m; // SMELL: no-op multiplication "for clarity"
        }

        // NEW FEATURE (the change we were asked to make): shipping 4.99 unless total > 150.
        decimal s = 4.99m;
        if (t > 150)
        {
            s = 0;
        }

        t = t + s;

        // SMELL: implicit banker's rounding; is that intentional? Nobody knows.
        return Math.Round(t, 2);
    }
}
