using CommunityToolkit.Mvvm.Input;
using SpoofDendrologist.Models;
using SpoofDendrologist.Services;
using System.Collections.ObjectModel;

namespace SpoofDendrologist.ViewsModels;

internal partial class FullInfoViewModel(INavigator navigator)
{
    private readonly INavigator navigator = navigator;
    public ObservableCollection<Entity> Entities { get; set; } = [];

    [RelayCommand]
    private void Exit()
    {
        navigator.CloseSlave();
    }

}
