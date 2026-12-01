namespace Module1;

internal class Car : Transport
{
    public Car(decimal maxWeightKg) : base("Car", maxWeightKg) { }

    public override decimal CalculateCost(Order order)
    {
        return 50m + 8m * order.DistanceKm + order.WeightKg;
    }
}
