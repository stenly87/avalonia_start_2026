using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Avalonia1125_2026;

public partial class WindowElements : Window
{
    private int _currentValue;

    public WindowElements()
    {
        InitializeComponent();
    }

    private void OnSpin(object? sender, SpinEventArgs e)
    {
        if (e.Direction == SpinDirection.Increase)
            _currentValue++;
        else
            _currentValue--;

        var btn = (ButtonSpinner)sender;
        btn.Content = $"Value: {_currentValue}";
    }
}