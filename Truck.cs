namespace Module1;

internal class Truck : Transport
{
    public Truck(decimal maxWeightKg) : base("Truck", maxWeightKg) { }

    public override decimal CalculateCost(Order order)
    {
        return 200m + 15m * order.DistanceKm + 0.5m * order.WeightKg;
    }
}
