namespace Model;

public class Temperature
{
    public double CalculateFahrenheitTemperature(double celsius)
    {
        var fahrenheit = celsius * (9.0 / 5.0) + 32;
        
        return fahrenheit;
    }
}