namespace Module1;

internal class CardPayment : IPaymentMethod
{
    public string Name => "card";

    public void Pay(decimal amount)
    {
        Console.WriteLine($"Card payment: {amount:0.00} UAH.");
    }
}
