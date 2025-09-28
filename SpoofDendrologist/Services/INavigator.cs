using SpoofDendrologist.Models;
using System.Collections.ObjectModel;

namespace SpoofDendrologist.Services;

internal interface INavigator
{
    public void ShowDetection(string imagePath);
    public void ShowSettings();
    public void ShowMain();
    public void CloseSlave();
    public void CloseMain();
    public void ShowFullInfo(ObservableCollection<Entity> entities);
    public string? SelectFile();
}
