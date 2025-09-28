using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SpoofDendrologist.Helpers;
using SpoofDendrologist.Models;
using SpoofDendrologist.Services;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace SpoofDendrologist.ViewsModels;

internal partial class DetectionViewModel(INavigator navigator, Settings settings, TreeDetector treeDetector, DataProcessor dataProcessor) : ObservableObject
{
    private readonly INavigator navigator = navigator;
    public Settings Settings { get; } = settings;
    public readonly TreeDetector treeDetector = treeDetector;
    public readonly DataProcessor dataProcessor = dataProcessor;
    [ObservableProperty]
    private Visibility _onWork;
    [ObservableProperty]
    private ImageDetection _imageDetection = null!;

    [RelayCommand]
    private void ShowSettings() =>
        navigator.ShowSettings();

    [RelayCommand]
    private void Back() =>
        navigator.ShowMain();

    [RelayCommand]
    private void Exit() =>
        navigator.CloseMain();

    [RelayCommand]
    private void ShowFullInfo() =>
        navigator.ShowFullInfo(ImageDetection.Entities);

    public async void DetectEntities()
    {
        OnWork = Visibility.Visible;
        var (success, resultDir) = await treeDetector.DetectTrees("model_yolo-seg.pt", ImageDetection.Path);
        treeDetector.Dispose();

        if (!success)
        {
            MessageBox.Show("Произошёл сбой\nПодробнее смотреть в лог файле");
            navigator.CloseMain();
            return;
        }

        string path = resultDir + "\\objects.json";

        if(!File.Exists(path))
        {
            MessageBox.Show("Деревьев или кустов на фото не было обнаружено");
            navigator.CloseMain();
            return;
        }

        List<EntityDTO>? entities = JsonSerializer.Deserialize<List<EntityDTO>>(File.ReadAllText(path), JsonOptions.Options);

        if(entities is null)
        {
            File.WriteAllText("Log.txt", "Error deserialization objects.json");
            navigator.CloseMain();
            return;
        }

        ImageDetection.Entities = [.. entities.Select(dataProcessor.Procces)];
        OnWork = Visibility.Collapsed;
    }
}
