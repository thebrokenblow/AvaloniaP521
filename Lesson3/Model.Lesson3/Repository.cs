namespace Model.Lesson3;

public class Repository
{
    public List<ShopItem> GetShopItems()
    {
        return new List<ShopItem>
        {
            new ShopItem
            {
                Name = "Клубника",
                Count = 20
            },
            new ShopItem
            {
                Name = "Банан",
                Count = 10
            }
        };
    }
}