using Microsoft.Extensions.DependencyInjection;
using SpoofDendrologist.Helpers;
using SpoofDendrologist.Models;
using SpoofDendrologist.ServiceRealizations;
using SpoofDendrologist.Services;
using SpoofDendrologist.Views;
using SpoofDendrologist.ViewsModels;
using System.IO;
using System.Security.Principal;
using System.Text.Json;
using System.Windows;

namespace SpoofDendrologist;

public partial class App : Application
{
    private IServiceProvider? serviceProvider;
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        services.AddSingleton<INavigator, Navigator>();
        services.AddTransient<SettingsView>();
        services.AddTransient<DetectionView>();
        services.AddTransient<MainView>();

        services.AddTransient<SettingsViewModel>();
        services.AddTransient<DetectionViewModel>();
        services.AddTransient<MainViewModel>();

        services.AddTransient<TreeDetector>();
        services.AddSingleton<Settings>();
        services.AddSingleton<DataProcessor>();

        serviceProvider = services.BuildServiceProvider();

        Initialize();

        serviceProvider.GetService<INavigator>()?.ShowMain();
    }

    private void Initialize()
    {
        Settings? settings = serviceProvider?.GetRequiredService<Settings>();
        bool status = false;
        if (File.Exists("configuration.txt"))
        {
            var set = JsonSerializer.Deserialize<Settings>(File.ReadAllText("configuration.txt"), JsonOptions.Options);
            if(set is not null)
            {
                settings!.BBoxVisibility = set.BBoxVisibility;
                settings.PoligonesVisibility = set.PoligonesVisibility;
                settings.PythonPath = set.PythonPath;
                settings.SavePath = set.SavePath;
                settings.ShowBBoxes = set.ShowBBoxes;
                settings.ShowPoligones = set.ShowPoligones;
                status = true;
            }
        }

        if (!status)
        {
            settings!.PythonPath = $"C:\\Users\\{WindowsIdentity.GetCurrent().Name.Split('\\').Last()}\\AppData\\Local\\Programs\\Python\\Python313\\python313.dll";
            settings!.SavePath = $"C:\\Users\\{WindowsIdentity.GetCurrent().Name.Split('\\').Last()}\\Documents";
            File.WriteAllText("configuration.txt", JsonSerializer.Serialize(settings, JsonOptions.Options));
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        base.OnExit(e);
    }
}
