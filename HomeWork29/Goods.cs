namespace HomeWork29;
internal enum GoodsQuality
{
    Normal,
    SlightlySpoiled,
    HalfSpoiled,
    AlmostAllSpoiled,
    CompletelySpoiled
}
internal class Goods
{
    public string Name { get; }
    public int Price { get; private set; }
    public int Weight { get; }
    public GoodsQuality Quality { get; private set; }

    public Goods(string name, int price, int weight, GoodsQuality quality)
    {
        Name = name;
        Price = price;
        Weight = weight;
        Quality = quality;
    }

    public void DegradeQuality()
    {
        switch (Quality)
        {
            case GoodsQuality.Normal:
                Quality = GoodsQuality.SlightlySpoiled;
                Price -= 2;
                break;
            case GoodsQuality.SlightlySpoiled:
                Quality = GoodsQuality.HalfSpoiled;
                Price -= 2;
                break;
            case GoodsQuality.HalfSpoiled:
                Quality = GoodsQuality.AlmostAllSpoiled;
                Price -= 2;
                break;
            case GoodsQuality.AlmostAllSpoiled:
                Quality = GoodsQuality.CompletelySpoiled;
                Price -= 2;
                break;
            case GoodsQuality.CompletelySpoiled:
                Price = 0;
                break;
        }
    }
}