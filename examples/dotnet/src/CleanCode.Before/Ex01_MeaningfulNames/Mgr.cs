namespace CleanCode.Before.Ex01_MeaningfulNames;

// SMELL: "Mgr" says nothing about what this class manages.
public class Mgr
{
    // SMELL: cryptic method and parameter names; "t" is a magic int flag (1 = regular, 2 = gold).
    // SMELL: positional decimal[] instead of a type: is x[0] the price or the quantity?
    public decimal Calc(List<decimal[]> l, int t)
    {
        decimal r = 0; // SMELL: "r" = result? rate? remainder?
        foreach (var x in l)
        {
            r += x[0] * x[1];
        }

        if (t == 2) // SMELL: magic number
        {
            r = r - r * 0.1m; // SMELL: magic number for the gold discount rate
        }

        return Math.Round(r, 2);
    }

    // SMELL: "Chk" hides the business question; "d" hides that it is an order total.
    public bool Chk(decimal d) => d >= 100;
}
