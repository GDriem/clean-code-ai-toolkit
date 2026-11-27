namespace CleanCode.Before.Ex19_AiCodeReview;

// Plausible AI-generated code: it compiles, reads well, has confident comments... and real defects.
// Each defect is tagged with SMELL and the severity used in docs/19-ai-code-review.md.
public class CheckoutService
{
    // SMELL [High]: double for money. 0.1 + 0.2 != 0.3 in binary floating point.
    private readonly Dictionary<string, double> _prices = new()
    {
        ["BOOK"] = 12.10,
        ["PEN"] = 1.10,
        ["MUG"] = 8.35,
    };

    private readonly Dictionary<string, double> _coupons = new()
    {
        ["SAVE10"] = 0.10,
    };

    public List<string> SentEmails = new();

    // AI comment: "Thread-safe and highly performant total calculation."
    public double CalculateTotal(string[] skus, string couponCode)
    {
        double subtotal = Subtotal(skus);

        // SMELL [High]: sync-over-async with .Result - can deadlock under a SynchronizationContext
        //               and blocks a thread-pool thread under load.
        double discount = GetDiscountRateAsync(couponCode).Result;

        return Math.Round(subtotal - subtotal * discount, 2);
    }

    public double Subtotal(string[] skus)
    {
        double subtotal = 0;
        foreach (var sku in skus)
        {
            subtotal += _prices[sku];
        }

        return subtotal;
    }

    // SMELL [Medium]: no CancellationToken - a cancelled HTTP request keeps doing work.
    public async Task<double> GetDiscountRateAsync(string couponCode)
    {
        await Task.Yield();
        return couponCode != null && _coupons.TryGetValue(couponCode, out var rate) ? rate : 0;
    }

    // SMELL [Critical]: async void - exceptions cannot be awaited or caught by the caller and, outside
    //                   this try/catch, would crash the process. The caller cannot know when it finished.
    public async void SendConfirmation(string email, double total)
    {
        try
        {
            await Task.Yield();

            // SMELL [Low] hallucination-like claim: "Contains('@') performs RFC 5322 compliant validation".
            if (!email.Contains("@"))
            {
                throw new ArgumentException("invalid email");
            }

            SentEmails.Add(email + " -> " + total);
        }
        catch
        {
            // SMELL [High]: swallowed exception - the customer never gets the email and nobody is told.
        }
    }

    // SMELL [Critical]: SQL built by string concatenation -> SQL injection.
    // (Sketch only: no real database is used in this repository.)
    public string BuildOrdersByCustomerQuery(string customerName) =>
        "SELECT Id, Total FROM Orders WHERE CustomerName = '" + customerName + "'";

    // SMELL [Medium] hallucination-like misuse: the AI comment claims "CancellationToken.None cancels
    // automatically after the default HttpClient timeout". It does not: None can never be cancelled.
    public Task<double> GetDiscountWithTimeoutAsync(string couponCode)
    {
        var token = CancellationToken.None;
        return Task.Run(() => GetDiscountRateAsync(couponCode), token);
    }

    // SMELL [Medium]: DateTime.Now (local time, untestable) used as an "UTC" timestamp.
    public DateTime ConfirmedAtUtc() => DateTime.Now;
}
