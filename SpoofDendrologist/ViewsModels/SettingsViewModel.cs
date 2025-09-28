using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SpoofDendrologist.Models;
using SpoofDendrologist.Services;

namespace SpoofDendrologist.ViewsModels;

internal partial class SettingsViewModel(INavigator navigator, Settings settings) : ObservableObject
{
    private readonly INavigator navigator = navigator;
    public Settings Settings { get; } = settings;

    [RelayCommand]
    private void Exit()
    {
        navigator.CloseSlave();
    }
}
