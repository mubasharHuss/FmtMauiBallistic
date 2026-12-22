using FmtMauiBallistic.Models;

namespace FmtMauiBallistic.Views.Controls;

public partial class StandardHeaderCard : ContentView
{
    public StandardHeaderCard()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty HeaderProperty =
        BindableProperty.Create(
            nameof(Header),
            typeof(StandardHeaderCardModel),
            typeof(StandardHeaderCard));

    public StandardHeaderCardModel Header
    {
        get => (StandardHeaderCardModel)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }
}