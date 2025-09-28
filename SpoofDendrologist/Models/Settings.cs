using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows;
using System.Windows.Media;

namespace SpoofDendrologist.Models;

internal partial class Settings : ObservableObject
{
    public string PythonPath { get; set; } = null!;
    public string SavePath { get; set; } = null!;
    public string ModulePath { get; set; } = null!;

    private bool showBBoxes = true;
    private bool showPolygones = true;
    [ObservableProperty]
    private Visibility _bBoxVisibility = Visibility.Visible;
    [ObservableProperty]
    private Visibility _polygonesVisibility = Visibility.Visible;
    public bool ShowBBoxes
    {
        get => showBBoxes;
        set
        {
            showBBoxes = value;
            BBoxVisibility = value ? Visibility.Visible : Visibility.Collapsed;
        }
    }
    public bool ShowPolygones
    {
        get => showPolygones;
        set
        {
            showPolygones = value;
            PolygonesVisibility = value ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
