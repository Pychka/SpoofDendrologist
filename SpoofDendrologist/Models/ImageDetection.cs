using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace SpoofDendrologist.Models;

internal partial class ImageDetection : ObservableObject
{
    [ObservableProperty]
    private string _path = null!;
    [ObservableProperty]
    private ObservableCollection<Entity> _entities = [];
}
