using Avalonia.Controls;
using ViewModel.Lesson3;

namespace View.Lesson3;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}