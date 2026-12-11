using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace Avalonia1125_2026;

public partial class WindowBinding : Window
{
    private string _someText = "Привет из класса WindowBinding";

    public string SomeText
    {
        get => _someText;
        set => _someText = value;
    }

    public WindowBinding()
    {
        InitializeComponent();
        this.DataContext = this;
        TextBox.DataContext = new AnotherBindingClass();
        
    }

    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        checkText.Text = SomeText;
    }

    private void CheckText_OnLostFocus(object? sender, FocusChangedEventArgs e)
    {
        
    }
}

public class AnotherBindingClass : INotifyPropertyChanged
{
    public string SomeText
    {
        get;
        set
        {
            if (value == field) return;
            field = value;
            OnPropertyChanged();
        }
    } = "Тут значение такого же свойства в другом классе";


    public float SomeFloat
    {
        get;
        set
        {
            if (value.Equals(field)) return;
            field = value;
            OnPropertyChanged();
        }
    }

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