using ViewModel.Lesson5.Pages;
using ViewModel.Lesson5.Pages.Abstractions;

namespace ViewModel.Lesson5.Factories;

public class FactoryPageViewModel
{
    private readonly Dictionary<Type, PageViewModel> _pageViewModelByType = [];

    private readonly MainViewModel _mainViewModel;
    public FactoryPageViewModel(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
        
        _pageViewModelByType.Add(typeof(MainPageViewModel), new MainPageViewModel());
        _pageViewModelByType.Add(typeof(AccountPageViewModel), new AccountPageViewModel());
    }

    public PageViewModel Create<T>()
    {
        if (_mainViewModel.CurrentPage is T)
        {
            return _mainViewModel.CurrentPage;
            
        }
        
        var pageViewModel = _pageViewModelByType[typeof(T)];
        
        return pageViewModel;
    }
}