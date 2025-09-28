using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using SpoofDendrologist.Models;
using SpoofDendrologist.Services;
using SpoofDendrologist.Views;
using SpoofDendrologist.ViewsModels;
using System.Collections.ObjectModel;
using System.Windows;

namespace SpoofDendrologist.ServiceRealizations;

internal class Navigator(IServiceProvider serviceProvider) : INavigator
{
    private Window? _currentWindow;
    private Window? _currentSlaveWindow;

    public void ShowDetection(string imagePath)
    {
        var viewModel = CreateWindow<DetectionView, DetectionViewModel>();
        viewModel!.ImageDetection = new() { Path = imagePath };
        viewModel.DetectEntities();
    }

    public void ShowFullInfo(ObservableCollection<Entity> entities)
    {
        var vm = CreateSlaveWindow<FullInfoView, FullInfoViewModel>();
        vm!.Entities = entities;
    }

    public void ShowSettings() =>
        CreateSlaveWindow<SettingsView, SettingsViewModel>();

    public void CloseSlave() =>
        _currentSlaveWindow?.Close();

    public void CloseMain() =>
        _currentWindow?.Close();

    public void ShowMain() =>
        CreateWindow<MainView, MainViewModel>();

    public string? SelectFile()
    {
        OpenFileDialog openFileDialog = new()
        {
            Multiselect = false,
            Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*"
        };
        return openFileDialog.ShowDialog() == true ? openFileDialog.FileName : null;
    }

    private TViewModel? CreateWindow<TView, TViewModel>() where TView : Window where TViewModel : class
    {
        TView? window = serviceProvider.GetService<TView>();
        TViewModel? mvm = serviceProvider.GetService<TViewModel>();
        window!.DataContext = mvm;
        window.Show();
        _currentWindow?.Close();
        _currentWindow = window;
        return mvm;
    }
    private TViewModel? CreateSlaveWindow<TView, TViewModel>(bool blockUI = false) where TView : Window where TViewModel : class
    {
        TView? window = serviceProvider.GetService<TView>();
        TViewModel? mvm = serviceProvider.GetService<TViewModel>();
        window!.DataContext = mvm;
        window.Owner = _currentWindow;
        if (blockUI)
            window.ShowDialog();
        else
            window.Show();
        _currentSlaveWindow = window;
        return mvm;
    }
}
