using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace Avalonia1125_2026;

public partial class WindowStyles : Window
{
    public WindowStyles()
    {
        InitializeComponent();
    }

    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        ; // cancel - срабатывает по кнопке esc
    }

    private void Button_OnClick2(object? sender, RoutedEventArgs e)
    {
        ; // default - срабатывает по кнопке enter, если не указан фокус на другие кнопки
    }

    private void Button_OnClick3(object? sender, RoutedEventArgs e)
    {
        ;
    }
}