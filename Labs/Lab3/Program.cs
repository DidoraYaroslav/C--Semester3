namespace Lab3
{
    internal class Program
    {
        static void Main()
        {
            Hunter first = new Hunter("Robin");
            Hunter second = new Hunter("Alex");
            const int rounds = 5;

            Console.WriteLine($"Hunting competition: {rounds} rounds. Most prey wins.");
            PrintStatus(first);
            PrintStatus(second);

            for (int round = 1; round <= rounds; round++)
            {
                Console.WriteLine($"\nRound {round} of {rounds}");
                TakeTurn(first);
                TakeTurn(second);
                if (first.Health == 0 && second.Health == 0)
                {
                    break;
                }
            }

            PrintResults(first, second);
        }

        static void TakeTurn(Hunter hunter)
        {
            if (hunter.Health == 0)
            {
                Console.WriteLine($"{hunter.Name} has no health left and skips this turn.");
                return;
            }

            while (true)
            {
                Console.WriteLine($"{hunter.Name}: 1 - Hunt, 2 - Buy an arrow ({Hunter.ArrowPrice} gold), 3 - View status, 4 - Pass");
                switch (Console.ReadLine())
                {
                    case "1":
                        if (hunter.Hunt())
                        {
                            return;
                        }
                        break;
                    case "2":
                        Console.WriteLine(hunter.BuyArrow());
                        break;
                    case "3":
                        PrintStatus(hunter);
                        break;
                    case "4":
                    case null:
                        Console.WriteLine($"{hunter.Name} passes.");
                        return;
                    default:
                        Console.WriteLine("Choose a number from 1 to 4.");
                        break;
                }
            }
        }

        static void PrintStatus(Hunter hunter)
        {
            Console.WriteLine($"{hunter.Name}: health = {hunter.Health}, gold = {hunter.Gold}, arrows = {hunter.Arrows}, prey = {hunter.Prey}");
        }

        static void PrintResults(Hunter first, Hunter second)
        {
            Console.WriteLine("\nFinal results");
            PrintStatus(first);
            PrintStatus(second);

            if (first.Prey == second.Prey)
            {
                Console.WriteLine("Draw!");
                return;
            }

            Hunter winner = first.Prey > second.Prey ? first : second;
            Console.WriteLine($"Winner: {winner.Name}");
        }
    }

    internal class Hunter
    {
        public const int ArrowPrice = 2;
        public string Name { get; }
        public int Health { get; private set; } = 3;
        public int Gold { get; private set; } = 4;
        public int Arrows { get; private set; } = 3;
        public int Prey { get; private set; }

        public Hunter(string name)
        {
            Name = name;
        }

        public bool Hunt()
        {
            if (Health == 0 || Arrows == 0)
            {
                Console.WriteLine("Cannot hunt without health and arrows.");
                return false;
            }

            Arrows--;
            if (Random.Shared.Next(2) == 0)
            {
                Prey++;
                Gold += 2;
                Console.WriteLine($"{Name} used one arrow and gained 1 prey and 2 gold.");
            }
            else
            {
                Health--;
                Console.WriteLine($"{Name} used one arrow, found no prey and lost 1 health.");
            }

            return true;
        }

        public string BuyArrow()
        {
            if (Gold < ArrowPrice)
            {
                return "Not enough gold to buy an arrow.";
            }

            Gold -= ArrowPrice;
            Arrows++;
            return $"{Name} bought one arrow. Gold: {Gold}, arrows: {Arrows}.";
        }
    }
}
