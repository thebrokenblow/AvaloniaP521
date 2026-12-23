using Avalonia;
using Avalonia.Controls;

namespace View.Lesson6.Components;

public partial class ProductCard : UserControl
{
    public static readonly StyledProperty<string?> ProductNameProperty =
        AvaloniaProperty.Register<ProductCard, string?>(nameof(ProductName));

    public string? ProductName
    {
        get => GetValue(ProductNameProperty);
        set => SetValue(ProductNameProperty, value); 
    }

    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<ProductCard, string?>(nameof(Description));

    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }
    
    public static readonly StyledProperty<decimal?> PriceProperty =
        AvaloniaProperty.Register<ProductCard, decimal?>(nameof(Price));

    public decimal? Price 
    {
        get => GetValue(PriceProperty);
        set => SetValue(PriceProperty, value);
    }

    public ProductCard()
    {
        InitializeComponent();
    }
}