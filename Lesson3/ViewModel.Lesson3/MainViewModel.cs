using Model.Lesson3;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ViewModel.Lesson3;

public class MainViewModel
{
    public ObservableCollection<ShopItemVm> Cart { get; set; }

    public string Name { get; set; }
    public int Count { get; set; }

    public RelayCommand AddCommand { get; }
    public RelayCommand RemoveCommand { get; }

    private Repository _repository = new();
    public MainViewModel()
    {
        AddCommand = new RelayCommand(_ => Add());
        RemoveCommand = new RelayCommand((parameter) => Remove(parameter));
        
        var shopItems = _repository.GetShopItems();
        Cart = new ObservableCollection<ShopItemVm>(shopItems.Select(x => new ShopItemVm
        {
            Name = x.Name,
            Count = x.Count
        }));
    }
    
    private void Remove(object? parameter)
    {
        if (parameter is ShopItemVm shopItem)
        {
            Cart.Remove(shopItem);
        }
    }

    private void Add()
    {
        Cart.Add(new ShopItemVm
        {
            Name = Name, 
            Count = Count
        });
    }
}