using System.ComponentModel;
using System.Runtime.CompilerServices;
using Model;

namespace ViewModel;

public class MainViewModel : INotifyPropertyChanged
{
    public double Celsius
    {
        get
        {
            return celsius;
        }
        set
        {
            celsius = value;

            var temperature = new Temperature();
            Fahrenheit = temperature.CalculateFahrenheitTemperature(celsius);
        }
    }
    
    public double Fahrenheit
    {
        get
        {
            return fahrenheit;
        }
        set
        {
            fahrenheit = value;
            OnPropertyChanged();
        }
    }

    private double celsius;
    private double fahrenheit;
    
    
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}