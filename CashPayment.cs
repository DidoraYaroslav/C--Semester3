namespace Module1;

internal class CashPayment : IPaymentMethod
{
    public string Name => "cash";

    public void Pay(decimal amount)
    {
        Console.WriteLine($"Cash payment: {amount:0.00} UAH.");
    }
}
