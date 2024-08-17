namespace HomeWork29;

public class Trader
{
    public string Name { get; set; }
    private decimal Money { get; set; }
    public int Capacity { get; set; }
    public List<Goods> Inventory { get; set; }

    public Trader(string name, decimal money, int capacity)
    {
        Name = name;
        Money = money;
        Capacity = capacity;
        Inventory = new List<Goods>();
    }

    public void BuyGoods(Goods goods)
    {
        if (Money >= goods.Price && Capacity >= goods.Weight)
        {
            Inventory.Add(goods);
            Money -= goods.Price;
            Capacity -= goods.Weight;
        }
    }
}