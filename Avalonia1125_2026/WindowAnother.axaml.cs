using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;

namespace Avalonia1125_2026;

public partial class WindowAnother : Window
{
    public WindowAnother()
    {
        InitializeComponent();
    }

    private void tuda(object? sender, RoutedEventArgs e)
    {
        slides.Next();
    }

    private void suda(object? sender, RoutedEventArgs e)
    {
        slides.Previous();
    }
}