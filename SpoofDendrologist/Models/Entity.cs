using CommunityToolkit.Mvvm.ComponentModel;
using SpoofDendrologist.Helpers;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SpoofDendrologist.Models;

internal partial class Entity : ObservableObject
{
    [ObservableProperty]
    private EntityType _type;
    [ObservableProperty]
    private string _objectName = null!;
    [ObservableProperty]
    private Rect _bbox;
    [ObservableProperty]
    private ObservableCollection<Point> _polygons = [];
    public PointCollection Points
    {
        get
        {
            var points = new PointCollection();
            foreach (var line in Polygons)
            {
                points.Add(new Point(line.X, line.Y));
            }
            return points;
        }
    }
}
