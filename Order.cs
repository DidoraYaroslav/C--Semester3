namespace Module1;

internal class Order
{
    public int Number { get; }
    public string Description { get; }
    public decimal WeightKg { get; }
    public decimal DistanceKm { get; }

    public Order(int number, string description, decimal weightKg, decimal distanceKm)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weightKg);
        ArgumentOutOfRangeException.ThrowIfNegative(distanceKm);
        Number = number;
        Description = description;
        WeightKg = weightKg;
        DistanceKm = distanceKm;
    }
}
