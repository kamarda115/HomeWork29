namespace HomeWork29;

public abstract class Program
{
    private static void Main()
    {
        var trader = new Trader("John", 100, 50);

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
            Event.CreateBanditsEvent()
        };

        var destinationCity = cities[new Random().Next(cities.Count)];
        Console.WriteLine($"Destination: {destinationCity.Name} ({destinationCity.Distance} leagues away)");

        var traveledDistance = 0;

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