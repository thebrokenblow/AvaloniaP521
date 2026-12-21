using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ViewModel.Lesson5.Factories;
using ViewModel.Lesson5.Pages;
using ViewModel.Lesson5.Pages.Abstractions;

namespace ViewModel.Lesson5;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty] 
    private PageViewModel _currentPage;

    private readonly FactoryPageViewModel _factoryPageViewModel;
    
    public MainViewModel()
    {
        _factoryPageViewModel = new FactoryPageViewModel(this);
        CurrentPage = _factoryPageViewModel.Create<AccountPageViewModel>();
    }
    
    [RelayCommand]
    private void GoMain()
    {
        CurrentPage = _factoryPageViewModel.Create<MainPageViewModel>();
    }

    [RelayCommand]
    private void GoAccount()
    {
        CurrentPage = _factoryPageViewModel.Create<AccountPageViewModel>();
    }
}
