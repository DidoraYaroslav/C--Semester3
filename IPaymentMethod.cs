namespace Module1;

internal interface IPaymentMethod
{
    string Name { get; }
    void Pay(decimal amount);
}
