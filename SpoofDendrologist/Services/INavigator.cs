namespace SpoofDendrologist.Services;

internal interface INavigator
{
    public void ShowDetection(string imagePath);
    public void ShowSettings();
    public void ShowMain();
    public void CloseSlave();
    public void CloseMain();

    public string? SelectFile();
}
