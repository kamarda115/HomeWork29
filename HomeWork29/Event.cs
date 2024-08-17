namespace HomeWork29;

internal class Event
{
    public string Name { get; set; }
    public Action<Trader> AffectTrader { get; set; }

    private Event(string name, Action<Trader> affectTrader)
    {
        Name = name;
        AffectTrader = affectTrader;
    }

    public static Event CreateRainEvent()
    {
        return new Event("Rain", trader =>
        {
            trader.Capacity -= 2;
            Console.WriteLine("It's raining! Your speed is reduced by 2.");
        });
    }

    public static Event CreateSmoothRoadEvent()
    {
        return new Event("Smooth Road", trader =>
        {
            trader.Capacity += 2;
            Console.WriteLine("You found a smooth road! Your speed is increased by 2.");
        });
    }

    public static Event CreateBanditsEvent()
    {
        return new Event("Bandits", trader =>
        {
            if (trader.Inventory.Count > 0)
            {
                var bestGoods = trader.Inventory.OrderByDescending(g => g.Price).First();
                trader.Inventory.Remove(bestGoods);
                Console.WriteLine($"Bandits attacked! They took your best goods: {bestGoods.Name}");
            }
            else
            {
                Console.WriteLine("Bandits attacked, but you have nothing to lose!");
            }
        });
    }
}