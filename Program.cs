namespace Module1;

internal class Program
{
    static void Main()
    {
        Bike bike = new Bike(maxWeightKg: 5);
        Car car = new Car(maxWeightKg: 200);
        Truck truck = new Truck(maxWeightKg: 2000);
        DeliveryService service = new DeliveryService(bike, car, truck);
        IPaymentMethod card = new CardPayment();
        IPaymentMethod cash = new CashPayment();

        Order documents = new Order(1, "Documents", 2, 4);
        Order books = new Order(2, "Books", 5, 10);
        Order flowers = new Order(3, "Flowers", 2, 11);
        Order furniture = new Order(4, "Furniture", 350, 8);
        Order machine = new Order(5, "Machine", 2500, 6);
        Order[] orders = { documents, books, flowers, furniture, machine };

        service.ShowActiveOrders();
        service.ShowHistory();
        foreach (Order order in orders)
        {
            service.AddOrder(order);
            service.ShowPrices(order);
        }
        service.AddOrder(documents);

        Console.WriteLine("\nAssignment checks");
        service.AssignOrder(99, car);
        service.AssignOrder(1, new Car(maxWeightKg: 200));
        service.DeliverOrder(1, card);
        service.AssignOrder(3, bike);
        service.AssignOrder(4, car);
        service.AssignOrder(5, truck);

        Console.WriteLine("\nFirst deliveries");
        service.AssignOrder(1, bike);
        service.AssignOrder(1, car);
        service.AssignOrder(2, bike);
        service.ShowPrices(books);
        service.AssignOrder(3, car);
        service.AssignOrder(4, truck);
        service.ShowActiveOrders();
        service.DeliverOrder(1, card);
        service.DeliverOrder(3, cash);
        service.DeliverOrder(4, card);

        Console.WriteLine("\nBike available again");
        service.AssignOrder(2, bike);
        service.DeliverOrder(2, cash);
        service.DeliverOrder(2, cash);
        service.ShowActiveOrders();
        service.ShowHistory();
    }
}
