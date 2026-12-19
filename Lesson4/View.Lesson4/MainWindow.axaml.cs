using Avalonia.Controls;
using ViewModel.Lesson4;

namespace View.Lesson4;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}