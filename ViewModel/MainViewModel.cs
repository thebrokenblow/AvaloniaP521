using Model;
using System.Collections.ObjectModel;

namespace ViewModel;

public class MainViewModel
{
    public ObservableCollection<ShopItem> Cart { get; set; } = [];

    public string Name { get; set; }
    public int Count { get; set; }

    public RelayCommand AddCommand { get; }
    public RelayCommand RemoveCommand { get; } 
    
    public MainViewModel()
    {
        Cart.Add(new ShopItem { Name = "Бананы", Count = 10 });
        AddCommand = new RelayCommand(_ => Add());
        RemoveCommand = new RelayCommand((parameter) => Remove(parameter));
    }
    
    private void Remove(object? parameter)
    {
        if (parameter is ShopItem shopItem)
        {
            Cart.Remove(shopItem);
        }
    }

    private void Add()
    {
        Cart.Add(new ShopItem { Name = Name, Count = Count });
    }
}