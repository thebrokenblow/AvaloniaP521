using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ViewModel.Lesson4;

public partial class MainViewModel : ObservableObject
{
   [ObservableProperty]
   [NotifyCanExecuteChangedFor(nameof(AddCommand))]
   private string _firstName;

   [ObservableProperty]
   [NotifyCanExecuteChangedFor(nameof(AddCommand))]
   private string _lastName;
   
   [RelayCommand(CanExecute = nameof(CanAdd))]
   private void Add()
   {
   }

   private bool CanAdd()
   {
      if (string.IsNullOrWhiteSpace(FirstName))
      {
         return false;
      }

      if (string.IsNullOrWhiteSpace(LastName))
      {
         return false;
      }
      
      return true;
   }
}