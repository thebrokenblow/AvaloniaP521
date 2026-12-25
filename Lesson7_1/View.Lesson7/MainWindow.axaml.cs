using Avalonia.Controls;
using ViewModel.Lesson7;

namespace View.Lesson7;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new RegistrationViewModel();
    }
}