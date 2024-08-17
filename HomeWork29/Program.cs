namespace HomeWork29;

public abstract class Program
{
    private static void Main()
    {
        var trader = new Trader("John", 100, 50);

        var goodsList = new List<Goods>
        {
            new("Meat", 10, 10, GoodsQuality.Normal),
            new("Grain", 5, 15, GoodsQuality.SlightlySpoiled),
            new("Fabric", 20, 5, GoodsQuality.Normal)
        };

        foreach (var goods in goodsList)
        {
            trader.BuyGoods(goods);
        }

        var cities = new List<City>
        {
            new("City A", 60),
            new("City B", 80),
            new("City C", 100)
        };

        var events = new List<Event>
        {
            Event.CreateRainEvent(),
            Event.CreateSmoothRoadEvent(),
            Event.CreateBanditsEvent(),
            Event.CreateTimePassageEvent()
        };

        var destinationCity = cities[new Random().Next(cities.Count)];
        Console.WriteLine($"Destination: {destinationCity.Name} ({destinationCity.Distance} leagues away)");

        int traveledDistance = 0;

        while (traveledDistance < destinationCity.Distance)
        {
            var currentEvent = events[new Random().Next(events.Count)];
            currentEvent.AffectTrader(trader);

            traveledDistance += trader.Capacity;
            Console.WriteLine($"Traveled: {traveledDistance} leagues");
        }

        Console.WriteLine($"Arrived at {destinationCity.Name}!");
    }
}