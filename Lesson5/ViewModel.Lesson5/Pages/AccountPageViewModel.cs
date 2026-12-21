using CommunityToolkit.Mvvm.ComponentModel;
using ViewModel.Lesson5.Pages.Abstractions;

namespace ViewModel.Lesson5.Pages;

public partial class AccountPageViewModel : PageViewModel
{
    [ObservableProperty] 
    private string _name;
    
    [ObservableProperty] 
    private string _lastName;
}