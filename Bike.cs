namespace Module1;

internal class Bike : Transport
{
    public Bike(decimal maxWeightKg) : base("Bike", maxWeightKg) { }

    public override decimal CalculateCost(Order order)
    {
        return 20m + 5m * order.DistanceKm;
    }

    public override bool CanTake(Order order)
    {
        return base.CanTake(order) && order.DistanceKm <= 10m;
    }
}
