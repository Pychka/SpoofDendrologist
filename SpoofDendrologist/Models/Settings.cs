using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows;
using System.Windows.Media;

namespace SpoofDendrologist.Models;

internal partial class Settings : ObservableObject
{
    public string PythonPath { get; set; } = null!;
    public string SavePath { get; set; } = null!;
    [ObservableProperty]
    private SolidColorBrush _boxColor = new();
    [ObservableProperty]
    private SolidColorBrush _polygonColor = new();

    private bool showBBoxes = true;
    private bool showPoligones = true;
    [ObservableProperty]
    private Visibility _bBoxVisibility = Visibility.Visible;
    [ObservableProperty]
    private Visibility _poligonesVisibility = Visibility.Visible;
    public bool ShowBBoxes
    {
        get => showBBoxes;
        set
        {
            showBBoxes = value;
            BBoxVisibility = value ? Visibility.Visible : Visibility.Collapsed;
        }
    }
    public bool ShowPoligones
    {
        get => showPoligones;
        set
        {
            showPoligones = value;
            PoligonesVisibility = value ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
