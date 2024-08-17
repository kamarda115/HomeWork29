namespace HomeWork29;

public abstract class Goods
{
    public string Name { get; set; }
    public int Weight { get; set; }
    public decimal Price { get; set; }
    public double Quality { get; set; }

    protected Goods(string name, int weight, decimal price, double quality)
    {
        Name = name;
        Weight = weight;
        Price = price;
        Quality = quality;
    }
}