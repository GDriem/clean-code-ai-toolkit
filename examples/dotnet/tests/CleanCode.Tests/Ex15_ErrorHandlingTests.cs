namespace CleanCode.Tests;

using After = CleanCode.After.Ex15_ErrorHandling;
using Before = CleanCode.Before.Ex15_ErrorHandling;

public sealed class Ex15_ErrorHandlingTests
{
    [Fact]
    public void Expected_outcomes_before_all_collapse_to_false()
    {
        var db = new Before.OrderDatabase();
        db.Orders[1] = new Before.StoredOrder { Id = 1 };
        db.Orders[2] = new Before.StoredOrder { Id = 2, Shipped = true };
        var service = new Before.OrderCancellationService(db);

        Assert.True(service.CancelOrder(1));
        Assert.False(service.CancelOrder(2));
        Assert.False(service.CancelOrder(99));
        Assert.Equal("Order not found", service.LastError); // the only clue is a string
    }

    [Fact]
    public void Expected_outcomes_after_are_explicit_values()
    {
        var store = new After.InMemoryOrderStore();
        store.Save(new After.Order(1, After.OrderStatus.Placed));
        store.Save(new After.Order(2, After.OrderStatus.Shipped));
        var service = new After.OrderCancellationService(store);

        Assert.Equal(After.CancellationOutcome.Cancelled, service.Cancel(1));
        Assert.Equal(After.OrderStatus.Cancelled, store.Find(1)?.Status);
        Assert.Equal(After.CancellationOutcome.AlreadyShipped, service.Cancel(2));
        Assert.Equal(After.CancellationOutcome.NotFound, service.Cancel(99));
    }

    [Fact]
    public void Before_hides_an_infrastructure_failure_behind_false()
    {
        var db = new Before.OrderDatabase { Available = false };
        var service = new Before.OrderCancellationService(db);

        Assert.False(service.CancelOrder(1)); // looks exactly like "not found"
        service.CancelMany([1, 2, 3]);        // and this swallows everything silently
    }

    [Fact]
    public void After_lets_an_infrastructure_failure_propagate()
    {
        var service = new After.OrderCancellationService(new UnavailableStore());

        Assert.Throws<IOException>(() => service.Cancel(1));
        Assert.Throws<IOException>(() => service.CancelMany([1, 2]));
    }

    [Fact]
    public void After_treats_an_invalid_id_as_a_programming_error() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new After.OrderCancellationService(new After.InMemoryOrderStore()).Cancel(0));

    [Fact]
    public void After_reports_every_outcome_of_a_batch()
    {
        var store = new After.InMemoryOrderStore();
        store.Save(new After.Order(1, After.OrderStatus.Placed));
        store.Save(new After.Order(2, After.OrderStatus.Shipped));

        var outcomes = new After.OrderCancellationService(store).CancelMany([1, 2, 3]);

        Assert.Equal(After.CancellationOutcome.Cancelled, outcomes[1]);
        Assert.Equal(After.CancellationOutcome.AlreadyShipped, outcomes[2]);
        Assert.Equal(After.CancellationOutcome.NotFound, outcomes[3]);
    }

    private sealed class UnavailableStore : After.IOrderStore
    {
        public After.Order? Find(int orderId) => throw new IOException("Database connection lost");

        public void Save(After.Order order) => throw new IOException("Database connection lost");
    }
}
