namespace CleanCode.Tests;

using After = CleanCode.After.Ex16_UnionTypes;
using Before = CleanCode.Before.Ex16_UnionTypes;

public sealed class Ex16_UnionTypesTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 27, 10, 0, 0, TimeSpan.Zero);

    public static TheoryData<decimal, string> Scenarios => new()
    {
        { 50m, "approved:AUTH-5000" },
        { 499.99m, "approved:AUTH-49999" },
        { 700m, "pending:REV-70000" },
        { 1000m, "pending:REV-100000" },
        { 1500m, "declined:Insufficient funds" },
        { 0m, "invalid" },
        { -5m, "invalid" },
    };

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void V1_exceptions_for_expected_results(decimal amount, string expected) =>
        Assert.Equal(expected, Before.ExceptionPaymentCaller.Describe(new Before.ExceptionPaymentProcessor(), amount));

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void V2_bool_return_loses_the_reason(decimal amount, string expected)
    {
        var approved = new Before.BoolPaymentProcessor().TryProcess(amount, out var code);

        Assert.Equal(expected.StartsWith("approved", StringComparison.Ordinal), approved);
        if (approved)
        {
            Assert.Equal(expected, $"approved:{code}");
        }

        // When false, we cannot tell "invalid" from "declined" from "pending".
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void V3_null_return_loses_the_reason(decimal amount, string expected)
    {
        var code = new Before.NullPaymentProcessor().Process(amount);

        Assert.Equal(expected.StartsWith("approved", StringComparison.Ordinal), code is not null);
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void V4_traditional_result(decimal amount, string expected) =>
        Assert.Equal(expected, Before.ResultPaymentCaller.Describe(new Before.ResultPaymentProcessor(), amount));

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void V5_csharp15_union_with_exhaustive_switch(decimal amount, string expected)
    {
        var result = new After.PaymentProcessor(new FixedTimeProvider(Now)).Process(amount);

        Assert.Equal(expected, After.PaymentResultDescriptions.Describe(result));
    }

    [Fact]
    public void Union_cases_carry_their_own_data()
    {
        var result = new After.PaymentProcessor(new FixedTimeProvider(Now)).Process(700m);

        var pending = Assert.IsType<After.PaymentPending>(result.Value);
        Assert.Equal(Now.AddHours(24), pending.ReviewDeadline);
        Assert.False(After.PaymentResultDescriptions.NeedsCustomerAction(result));
    }

    [Fact]
    public void Union_converts_implicitly_from_each_case()
    {
        After.PaymentResult result = new After.PaymentDeclined("Card expired");

        Assert.True(result is After.PaymentDeclined { Reason: "Card expired" });
        Assert.True(After.PaymentResultDescriptions.NeedsCustomerAction(result));
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
