using Legacy = CleanCode.Before.Ex09_Dip;
using Refactored = CleanCode.After.Ex09_Dip;

namespace CleanCode.Tests;

public sealed class Ex09_DipTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 27, 10, 0, 0, TimeSpan.Zero);

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private sealed class RecordingGateway(bool approve) : Refactored.IPaymentGateway
    {
        public int Calls { get; private set; }

        public bool Charge(string cardToken, decimal amount)
        {
            Calls++;
            return approve;
        }
    }

    public static TheoryData<decimal, string> ChargeCases => new()
    {
        { 50.00m, "Approved" },
        { 1000.00m, "Approved" },
        { 1000.01m, "Declined" },
    };

    [Theory]
    [MemberData(nameof(ChargeCases))]
    public void Fresh_cart_outcome_is_the_same_before_and_after(decimal amount, string expected)
    {
        // Before can only use the real clock: "just created" is the best we can do.
        var legacy = new Legacy.CheckoutService().Pay("tok_visa", amount, DateTime.UtcNow);

        var refactored = new Refactored.CheckoutService(new Refactored.SandboxBankGateway(), new FixedTimeProvider(Now))
            .Pay("tok_visa", amount, cartCreatedAt: Now);

        Assert.Equal(expected, legacy);
        Assert.Equal(expected, refactored.ToString());
    }

    [Fact]
    public void Old_cart_is_expired_before_and_after()
    {
        var legacy = new Legacy.CheckoutService().Pay("tok_visa", 10m, DateTime.UtcNow.AddHours(-2));

        var refactored = new Refactored.CheckoutService(new Refactored.SandboxBankGateway(), new FixedTimeProvider(Now))
            .Pay("tok_visa", 10m, cartCreatedAt: Now.AddHours(-2));

        Assert.Equal("Expired", legacy);
        Assert.Equal(Refactored.CheckoutOutcome.Expired, refactored);
    }

    [Theory]
    [InlineData(30, Refactored.CheckoutOutcome.Approved)]
    [InlineData(31, Refactored.CheckoutOutcome.Expired)]
    public void Cart_expiry_boundary_is_testable_with_a_fake_clock(int minutesOld, Refactored.CheckoutOutcome expected)
    {
        var checkout = new Refactored.CheckoutService(new RecordingGateway(approve: true), new FixedTimeProvider(Now));

        var outcome = checkout.Pay("tok_visa", 10m, cartCreatedAt: Now.AddMinutes(-minutesOld));

        Assert.Equal(expected, outcome);
    }

    [Fact]
    public void Expired_cart_never_reaches_the_bank()
    {
        var gateway = new RecordingGateway(approve: true);
        var checkout = new Refactored.CheckoutService(gateway, new FixedTimeProvider(Now));

        checkout.Pay("tok_visa", 10m, cartCreatedAt: Now.AddHours(-1));

        Assert.Equal(0, gateway.Calls);
    }
}
