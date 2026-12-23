using System.Collections.ObjectModel;

namespace ViewModel.Lesson6;

public class MainViewModel
{
    public ObservableCollection<ProductVm> Products { get; set; }

    public ProductVm SelectedProduct { get; set; }
    
    public MainViewModel()
    {
        Products = new ObservableCollection<ProductVm>
        {
            new ProductVm
            {
                ProductName = "Хлеб «Бородинский»",
                Description = "Тёмный, ароматный, из печи",
                Price = 45.90m,
                Category = "Выпечка",
                ImgUrl = "https://garlyn.ru/recipes/molochnyi-khleb?srsltid=AY6E962q4TxEFhE0JwMqzQXKahHpekr-TebdP1sKslj_IzeHr5NoMptC"
            },
            new ProductVm
            {
                ProductName = "Молоко 3.2%",
                Description = "Пастеризованное, 1 л",
                Price = 89.00m,
                Category = "Молочное",
                ImgUrl = "https://garlyn.ru/recipes/molochnyi-khleb?srsltid=AY6E962q4TxEFhE0JwMqzQXKahHpekr-TebdP1sKslj_IzeHr5NoMptC"
            },
            new ProductVm
            {
                ProductName = "Кофе в зёрнах 250 г",
                Description = "Обжарка medium, арабика",
                Price = 599.00m,
                Category = "Напитки",
                ImgUrl = "https://garlyn.ru/recipes/molochnyi-khleb?srsltid=AY6E962q4TxEFhE0JwMqzQXKahHpekr-TebdP1sKslj_IzeHr5NoMptC"
            },
            new ProductVm
            {
                ProductName = "Сыр «Гауда»",
                Description = "Полутвёрдый, 300 г",
                Price = 320.50m,
                Category = "Молочное",
                ImgUrl = "https://garlyn.ru/recipes/molochnyi-khleb?srsltid=AY6E962q4TxEFhE0JwMqzQXKahHpekr-TebdP1sKslj_IzeHr5NoMptC"
            },
        };

        SelectedProduct = Products.First();
    }
}
