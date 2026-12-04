using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Avalonia1125_2026;

public partial class WindowLists : Window
{
    public List<VoskoPlav> VoskoPlav { get; set; } = new();
    public WindowLists()
    {
        InitializeComponent();
        VoskoPlav.Add(new VoskoPlav{ Height = 100, Radius = 20, Title = "ЫЫЫЫasЫЫЫ", Width = 400});
        VoskoPlav.Add(new VoskoPlav{ Height = 12213, Radius = 15, Title = "ЫЫЫsaЫЫЫЫ", Width = 43});
        VoskoPlav.Add(new VoskoPlav{ Height = 23, Radius = 3, Title = "ЫЫЫЫassЫЫЫ", Width = 656});
        VoskoPlav.Add(new VoskoPlav{ Height = 100, Radius = 43, Title = "ЫЫЫЫssaЫЫЫ", Width = 123});
        VoskoPlav.Add(new VoskoPlav{ Height = 212, Radius = 22, Title = "ЫЫЫassaЫЫЫЫ", Width = 400});
        DataContext = this;
    }
}

public class VoskoPlav
{
    public string Title { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public double Radius { get; set; }
}