namespace HomeWork29;

internal class Goods
{
    public string Name { get; }
    public int Price { get; }
    public int Weight { get; }
    public GoodsQuality Quality { get; }

    public Goods(string name, int price, int weight, GoodsQuality quality)
    {
        Name = name;
        Price = price;
        Weight = weight;
        Quality = quality;
    }
}

internal enum GoodsQuality
{
    Normal,
    SlightlySpoiled
}