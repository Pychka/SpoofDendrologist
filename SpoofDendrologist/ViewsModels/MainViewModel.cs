using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SpoofDendrologist.Models;
using SpoofDendrologist.Services;
using System.Windows;

namespace SpoofDendrologist.ViewsModels;

internal partial class MainViewModel(INavigator navigator) : ObservableObject
{
    private readonly INavigator navigator = navigator;

    [RelayCommand]
    private void SelectImage()
    {
        string? path = navigator.SelectFile();
        if(path is null)
        {
            MessageBox.Show("Выберите фото!");
            return;
        }
        navigator.ShowDetection(path);
    }

    [RelayCommand]
    private void Exit()
    {
        navigator.CloseMain();
    }
}
