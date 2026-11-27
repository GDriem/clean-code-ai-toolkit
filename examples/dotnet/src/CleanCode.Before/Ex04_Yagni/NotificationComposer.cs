using System.Globalization;

namespace CleanCode.Before.Ex04_Yagni;

// SMELL: the business only sends order confirmations by email, in English.
public enum Channel { Email, Sms, Push, WhatsApp }

// SMELL: knobs nobody asked for ("we might need them later").
public class NotificationOptions
{
    public Channel Channel { get; set; } = Channel.Email;
    public string Locale { get; set; } = "en";
    public int MaxRetries { get; set; } = 3;
    public bool UseHtml { get; set; }
    public string TemplateOverride { get; set; }
}

public class NotificationComposer
{
    // SMELL: a template registry per locale and channel... holding exactly one template.
    private readonly Dictionary<string, Dictionary<Channel, string>> _templates = new()
    {
        ["en"] = new() { [Channel.Email] = "Order {orderId} confirmed. Total: {total}" },
    };

    public string ComposeOrderConfirmation(string orderId, decimal total, NotificationOptions options = null)
    {
        options ??= new NotificationOptions();
        if (options.Channel != Channel.Email || options.Locale != "en")
        {
            throw new NotImplementedException("Coming soon"); // SMELL: speculative API surface that throws
        }

        var template = options.TemplateOverride ?? _templates[options.Locale][options.Channel];
        var body = template
            .Replace("{orderId}", orderId)
            .Replace("{total}", total.ToString("0.00", CultureInfo.InvariantCulture));

        if (options.UseHtml)
        {
            body = "<p>" + body + "</p>"; // SMELL: untested branch for a hypothetical client
        }

        for (var attempt = 0; attempt < options.MaxRetries; attempt++)
        {
            if (body.Length > 0) break; // SMELL: "retry" around code that cannot fail
        }

        return body;
    }
}
