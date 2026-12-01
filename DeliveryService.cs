namespace Module1;

internal class DeliveryService
{
    private readonly List<Transport> fleet;
    private readonly Dictionary<int, Order> activeOrders = new();
    private readonly Dictionary<int, string> history = new();

    public DeliveryService(params Transport[] transports)
    {
        fleet = new List<Transport>(transports);
    }

    public void AddOrder(Order order)
    {
        if (history.ContainsKey(order.Number) || !activeOrders.TryAdd(order.Number, order))
            Console.WriteLine($"Order #{order.Number} already exists.");
    }

    public void ShowPrices(Order order)
    {
        Console.WriteLine($"Delivery options for #{order.Number} ({order.Description}, {order.WeightKg} kg, {order.DistanceKm} km):");
        bool found = false;
        foreach (Transport transport in fleet)
        {
            if (!transport.IsBusy && transport.CanTake(order))
            {
                Console.WriteLine($"  {transport.Name}: {transport.CalculateCost(order):0.00} UAH");
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("  No available transport.");
    }

    private Transport? FindAssignedTransport(Order order)
    {
        foreach (Transport transport in fleet)
        {
            if (transport.CurrentOrder == order)
                return transport;
        }
        return null;
    }

    public void AssignOrder(int number, Transport transport)
    {
        if (!activeOrders.TryGetValue(number, out Order? order))
            Console.WriteLine($"Order #{number} is not active.");
        else if (!fleet.Contains(transport))
            Console.WriteLine($"{transport.Name} is not registered.");
        else if (FindAssignedTransport(order) is not null)
            Console.WriteLine($"Order #{number} already has a transport.");
        else if (transport.TryAssign(order))
            Console.WriteLine($"Order #{number} assigned to {transport.Name}.");
        else if (transport.IsBusy)
            Console.WriteLine($"{transport.Name} is busy.");
        else
            Console.WriteLine($"{transport.Name} cannot take order #{number}: check weight or distance.");
    }

    public void DeliverOrder(int number, IPaymentMethod payment)
    {
        if (!activeOrders.TryGetValue(number, out Order? order))
        {
            Console.WriteLine($"Order #{number} is not active.");
            return;
        }

        Transport? transport = FindAssignedTransport(order);
        if (transport is null)
        {
            Console.WriteLine($"Order #{number} needs a transport first.");
            return;
        }

        decimal cost = transport.CalculateCost(order);
        payment.Pay(cost);
        history.Add(number, $"#{number} {order.Description} | {transport.Name} | {payment.Name} | {cost:0.00} UAH");
        activeOrders.Remove(number);
        transport.Release();
        Console.WriteLine($"Delivered order #{number}. {transport.Name} is free.");
    }

    public void ShowActiveOrders()
    {
        Console.WriteLine("Active orders:");
        if (activeOrders.Count == 0)
            Console.WriteLine("  None.");
        foreach (Order order in activeOrders.Values)
        {
            Transport? transport = FindAssignedTransport(order);
            Console.WriteLine($"  #{order.Number} {order.Description} | {transport?.Name ?? "awaiting transport"}");
        }
    }

    public void ShowHistory()
    {
        Console.WriteLine("Delivery history:");
        if (history.Count == 0)
            Console.WriteLine("  None.");
        foreach (string delivery in history.Values)
            Console.WriteLine($"  {delivery}");
    }
}
