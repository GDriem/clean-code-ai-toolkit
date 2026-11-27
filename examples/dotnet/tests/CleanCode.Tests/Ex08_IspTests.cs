using Legacy = CleanCode.Before.Ex08_Isp;
using Refactored = CleanCode.After.Ex08_Isp;

namespace CleanCode.Tests;

public sealed class Ex08_IspTests
{
    [Theory]
    [InlineData(1, "Order 1 for Ana: 120.50")]
    [InlineData(99, "Order 99 not found")]
    public void Summary_of_an_archived_order_is_the_same_before_and_after(int orderId, string expected)
    {
        var legacyStore = new Legacy.ArchivedOrderStore([new Legacy.Order { Id = 1, Customer = "Ana", Total = 120.5m }]);
        var refactoredStore = new Refactored.ArchivedOrderStore([new Refactored.Order(1, "Ana", 120.5m)]);

        Assert.Equal(expected, new Legacy.OrderSummaryService(legacyStore).Describe(orderId));
        Assert.Equal(expected, new Refactored.OrderSummaryService(refactoredStore).Describe(orderId));
    }

    [Fact]
    public void Before_the_archive_exposes_writes_that_blow_up_at_runtime()
    {
        var archive = new Legacy.ArchivedOrderStore([]);

        Assert.Throws<NotSupportedException>(() => archive.Save(new Legacy.Order { Id = 2 }));
    }

    [Fact]
    public void After_the_archive_is_not_a_writer_at_compile_time()
    {
        Assert.False(typeof(Refactored.IOrderWriter).IsAssignableFrom(typeof(Refactored.ArchivedOrderStore)));
    }

    [Fact]
    public void A_live_store_plays_both_reader_and_writer_roles()
    {
        var store = new Refactored.InMemoryOrderStore();

        Assert.IsAssignableFrom<Refactored.IOrderWriter>(store);

        store.Save(new Refactored.Order(7, "Luis", 15m));

        Assert.Equal("Order 7 for Luis: 15.00", new Refactored.OrderSummaryService(store).Describe(7));
    }
}
