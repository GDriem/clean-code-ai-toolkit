using Legacy = CleanCode.Before.Ex07_Lsp;
using Refactored = CleanCode.After.Ex07_Lsp;

namespace CleanCode.Tests;

public sealed class Ex07_LspTests
{
    private static readonly string[] ExpectedMixedRefund = ["Refunded 30.00 to card", "Issued 20.00 as store credit"];

    [Fact]
    public void Refunding_a_mixed_order_gives_the_same_result_before_and_after()
    {
        var legacy = new Legacy.RefundService().RefundOrder(
            [new Legacy.CardPayment(30m), new Legacy.GiftCardPayment(20m)]);

        var refactored = Refactored.RefundService.RefundOrder(
            [new Refactored.CardPayment(30m), new Refactored.GiftCardPayment(20m)]);

        Assert.Equal(ExpectedMixedRefund, legacy);
        Assert.Equal(ExpectedMixedRefund, refactored);
    }

    [Fact]
    public void Before_a_gift_card_used_through_the_base_type_throws()
    {
        Legacy.Payment payment = new Legacy.GiftCardPayment(20m);

        Assert.Throws<NotSupportedException>(() => payment.Refund());
    }

    public static TheoryData<Refactored.Payment> AllPaymentKinds =>
    [
        new Refactored.CardPayment(10m),
        new Refactored.GiftCardPayment(10m),
    ];

    [Theory]
    [MemberData(nameof(AllPaymentKinds))]
    public void After_every_payment_kind_honors_the_reverse_contract(Refactored.Payment payment)
    {
        var reversal = payment.Reverse();

        Assert.Contains("10.00", reversal, StringComparison.Ordinal);
    }
}
