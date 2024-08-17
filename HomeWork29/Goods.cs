namespace HomeWork29;

public abstract class Goods
{
    public string Name { get; }
    public int Weight { get; }
    public decimal Price { get; }

    protected Goods(string name, int weight, decimal price, double quality)
    {
        Name = name;
        Weight = weight;
        Price = price;
    }
}