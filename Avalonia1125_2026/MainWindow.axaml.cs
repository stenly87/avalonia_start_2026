using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Avalonia1125_2026;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ClickButton1(object? sender, RoutedEventArgs e)
    {
        Title = "Нажата нижняя кнопка";
    }

    private void ClickButton2(object? sender, RoutedEventArgs e)
    {
        Title = "Нажата верхняя кнопка";
        e.Handled = true; // помечаем событие обработанным
    }
}