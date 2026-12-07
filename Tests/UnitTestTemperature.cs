using Model;

namespace Tests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void Test1()
    {
        //A A A

        var c = 100;

        var temperature = new Temperature();
        var fahrenheit = temperature.CalculateFahrenheitTemperature(c);
        
        Assert.That(fahrenheit, Is.EqualTo(212.0));
    }
}