namespace HomeWork29;

internal class Trader
{
    private int Money { get; set; }
    public int Capacity { get; set; }
    public List<Goods> Inventory { get; }
    private int CurrentLoad { get; set; }

    public Trader(string name, int money, int capacity)
    {
        Money = money;
        Capacity = capacity;
        Inventory = new List<Goods>();
        CurrentLoad = 0;
    }

    public void BuyGoods(Goods goods)
    {
        if (Money >= goods.Price && CurrentLoad + goods.Weight <= Capacity)
        {
            Inventory.Add(goods);
            Money -= goods.Price;
            CurrentLoad += goods.Weight;
            Console.WriteLine($"Bought {goods.Name} ({goods.Quality}) for {goods.Price} gold. Current load: {CurrentLoad}/{Capacity}");
        }
        else
        {
            Console.WriteLine("Not enough money or capacity to buy this goods.");
        }
    }
}