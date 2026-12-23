using System.Collections.ObjectModel;

namespace ViewModel.Lesson6;


public class MainWindowViewModel
{
    public ObservableCollection<ProductVm> Products { get; } = new()
    {
        new ProductVm
        {
            Name = "Хлеб «Бородинский»",
            Description = "Тёмный, ароматный, из печи",
            Price = 45.90m,
            Category = "Выпечка",
        },
        new ProductVm
        {
            Name = "Молоко 3.2%",
            Description = "Пастеризованное, 1 л",
            Price = 89.00m,
            Category = "Молочное",
            InStock = true
        },
        new ProductVm
        {
            Name = "Кофе в зёрнах 250 г",
            Description = "Обжарка medium, арабика",
            Price = 599.00m,
            Category = "Напитки",
            InStock = false
        },
        new ProductVm
        {
            Name = "Сыр «Гауда»",
            Description = "Полутвёрдый, 300 г",
            Price = 320.50m,
            Category = "Молочное",
        },
    };
}