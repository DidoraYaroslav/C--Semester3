namespace Module1;

internal abstract class Transport
{
    public string Name { get; }
    public decimal MaxWeightKg { get; }
    public Order? CurrentOrder { get; private set; }
    public bool IsBusy => CurrentOrder is not null;

    protected Transport(string name, decimal maxWeightKg)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxWeightKg);
        Name = name;
        MaxWeightKg = maxWeightKg;
    }

    public abstract decimal CalculateCost(Order order);

    public virtual bool CanTake(Order order)
    {
        return order.WeightKg <= MaxWeightKg;
    }

    public bool TryAssign(Order order)
    {
        if (IsBusy || !CanTake(order))
            return false;

        CurrentOrder = order;
        return true;
    }

    public void Release()
    {
        CurrentOrder = null;
    }
}
