# 04 · YAGNI (You Aren't Gonna Need It)

## Problem

The business sends one notification: an English order-confirmation email. The Before composer was built
"for the future": channels (SMS, Push, WhatsApp), locales, retries, HTML mode and template overrides.
All of that is untested, half of it throws `NotImplementedException`, and it all must be read and maintained.

## Before

[`src/CleanCode.Before/Ex04_Yagni/NotificationComposer.cs`](../src/CleanCode.Before/Ex04_Yagni/NotificationComposer.cs)

```csharp
public enum Channel { Email, Sms, Push, WhatsApp }
public class NotificationOptions { Channel, Locale, MaxRetries, UseHtml, TemplateOverride }

if (options.Channel != Channel.Email || options.Locale != "en")
    throw new NotImplementedException("Coming soon");
...
for (var attempt = 0; attempt < options.MaxRetries; attempt++) { if (body.Length > 0) break; }
```

## After

[`src/CleanCode.After/Ex04_Yagni/OrderConfirmation.cs`](../src/CleanCode.After/Ex04_Yagni/OrderConfirmation.cs)

```csharp
public sealed record EmailMessage(string Subject, string Body);

public static EmailMessage ComposeEmail(string orderId, decimal total) => new(
    Subject: $"Order {orderId} confirmed",
    Body: string.Create(CultureInfo.InvariantCulture, $"Order {orderId} confirmed. Total: {total:0.00}"));
```

## Principle

Implement things when you actually need them, not when you foresee that you might.
Speculative generality costs now (build, test, read) and is usually wrong about the future.

## Why the change

- Removed every option with no caller: the public surface no longer advertises features that throw.
- The template engine collapsed to an interpolated string with an explicit culture.
- A real subject was added, because the email actually needs one.

## Benefits

- 50+ lines became 10; nothing untested is shipped.
- When SMS really arrives, it is designed with real requirements instead of guesses.

## Trade-offs

- A future feature may require refactoring this code. That is fine: refactoring small, tested code is cheap.

## When NOT to apply

- Decisions that are expensive to change later: public API/wire contracts, data schemas, security, observability hooks.
- Known, committed requirements for the next iteration (that is planning, not speculation).
- Library code for many unknown consumers needs more extension points than application code.

## Tests

[`tests/CleanCode.Tests/Ex04_YagniTests.cs`](../tests/CleanCode.Tests/Ex04_YagniTests.cs) proves the body is
identical and shows that the Before "options" only throw.
