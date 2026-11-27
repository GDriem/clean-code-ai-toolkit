namespace CleanCode.Before.Ex14_Overengineering;

// The requirement: "10% off orders of 100 or more; coupon WELCOME5 takes 5 off; never below zero."
// What an eager AI assistant (or an eager human) produced when asked for an "enterprise-grade, scalable" solution:

// SMELL: generic repository over an in-memory list that is only ever read.
public interface IRepository<T> where T : IEntity
{
    T GetById(string id);
    IEnumerable<T> GetAll();
    void Add(T entity);
}

public interface IEntity
{
    string Id { get; }
}

public class GenericRepository<T> : IRepository<T> where T : IEntity
{
    private readonly List<T> _items = new();
    public T GetById(string id) => _items.FirstOrDefault(x => x.Id == id);
    public IEnumerable<T> GetAll() => _items;
    public void Add(T entity) => _items.Add(entity);
}

// SMELL: a "context" object that just wraps two values.
public class DiscountContext
{
    public decimal Subtotal { get; set; }
    public string CouponCode { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new(); // SMELL: speculative generality, never used
}

// SMELL: strategy pattern for two if-statements.
public interface IDiscountStrategy : IEntity
{
    int Priority { get; }
    bool IsApplicable(DiscountContext context);
    decimal Calculate(DiscountContext context);
}

public abstract class DiscountStrategyBase<TContext> : IDiscountStrategy where TContext : DiscountContext
{
    public abstract string Id { get; }
    public virtual int Priority => 0;
    public bool IsApplicable(DiscountContext context) => IsApplicableCore((TContext)context);
    public decimal Calculate(DiscountContext context) => CalculateCore((TContext)context);
    protected abstract bool IsApplicableCore(TContext context);
    protected abstract decimal CalculateCore(TContext context);
}

public class VolumeDiscountStrategy : DiscountStrategyBase<DiscountContext>
{
    public override string Id => "VOLUME";
    public override int Priority => 1;
    protected override bool IsApplicableCore(DiscountContext context) => context.Subtotal >= 100m;
    protected override decimal CalculateCore(DiscountContext context) => context.Subtotal * 0.10m;
}

public class CouponDiscountStrategy : DiscountStrategyBase<DiscountContext>
{
    public override string Id => "COUPON";
    public override int Priority => 2;
    protected override bool IsApplicableCore(DiscountContext context) => context.CouponCode == "WELCOME5";
    protected override decimal CalculateCore(DiscountContext context) => 5m;
}

// SMELL: factory of factories; the "configuration" is hard-coded anyway.
public interface IDiscountStrategyFactory
{
    IEnumerable<IDiscountStrategy> CreateStrategies();
}

public class DiscountStrategyFactory : IDiscountStrategyFactory
{
    private readonly IRepository<IDiscountStrategy> _repository;

    public DiscountStrategyFactory(IRepository<IDiscountStrategy> repository)
    {
        _repository = repository;
        _repository.Add(new VolumeDiscountStrategy());
        _repository.Add(new CouponDiscountStrategy());
    }

    public IEnumerable<IDiscountStrategy> CreateStrategies() => _repository.GetAll().OrderBy(s => s.Priority);
}

public interface IDiscountCalculationService
{
    decimal CalculateDiscountedTotal(DiscountContext context);
}

// SMELL: four types and two interfaces between the caller and "subtotal - discount".
public class DiscountCalculationService : IDiscountCalculationService
{
    private readonly IDiscountStrategyFactory _factory;

    public DiscountCalculationService(IDiscountStrategyFactory factory) => _factory = factory;

    public decimal CalculateDiscountedTotal(DiscountContext context)
    {
        decimal total = context.Subtotal;
        foreach (var strategy in _factory.CreateStrategies())
        {
            if (strategy.IsApplicable(context))
            {
                total -= strategy.Calculate(context);
            }
        }

        return Math.Max(total, 0m);
    }
}

// Usage (yes, all of this is needed to apply a discount):
//   var service = new DiscountCalculationService(
//       new DiscountStrategyFactory(new GenericRepository<IDiscountStrategy>()));
//   var total = service.CalculateDiscountedTotal(new DiscountContext { Subtotal = 120m, CouponCode = "WELCOME5" });
