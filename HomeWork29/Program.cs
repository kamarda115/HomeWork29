namespace HomeWork29;

public abstract class Program
{
    private static void Main()
    {
        var cities = new List<City>
        {
            new City("City A", 60),
            new City("City B", 80),
            new City("City C", 100)
        };

        var events = new List<Event>
        {
            Event.CreateRainEvent(),
            Event.CreateSmoothRoadEvent(),
            Event.CreateBanditsEvent()
        };
    }
}