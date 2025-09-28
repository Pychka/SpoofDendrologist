using Microsoft.Extensions.DependencyInjection;
using SpoofDendrologist.Helpers;
using SpoofDendrologist.Models;
using SpoofDendrologist.ServiceRealizations;
using SpoofDendrologist.Services;
using SpoofDendrologist.Views;
using SpoofDendrologist.ViewsModels;
using System.Diagnostics;
using System.IO;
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
        services.AddTransient<FullInfoView>();

        services.AddTransient<SettingsViewModel>();
        services.AddTransient<FullInfoViewModel>();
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
        try
        {
            Settings? settings = serviceProvider?.GetRequiredService<Settings>();
            bool status = false;
            if (File.Exists("configuration.txt"))
            {
                var set = JsonSerializer.Deserialize<Settings>(File.ReadAllText("configuration.txt"), JsonOptions.Options);
                if (!File.Exists(set?.PythonPath))
                    status = false;
                else
                {
                    settings!.BBoxVisibility = set.BBoxVisibility;
                    settings.PolygonesVisibility = set.PolygonesVisibility;
                    settings.PythonPath = set.PythonPath;
                    settings.SavePath = set.SavePath;
                    settings.ModulePath = set.ModulePath;
                    settings.ShowBBoxes = set.ShowBBoxes;
                    settings.ShowPolygones = set.ShowPolygones;
                    status = true;
                }
            }

            if (!status)
            {
                string? pythonDir = GetPythonDll();
                if (string.IsNullOrEmpty(pythonDir))
                {
                    File.WriteAllText("Log.txt", "Error: Python is not found");
                    Environment.Exit(0);
                    return;
                }
                string[] dlls = Directory.GetFiles(pythonDir, "*.dll");
                settings!.PythonPath = dlls.Where(x => x.StartsWith(pythonDir + "\\python")).OrderByDescending(x => x.Length).FirstOrDefault()!;
                if (settings.PythonPath is null)
                {
                    File.WriteAllText("Log.txt", "Error: Python is not found");
                    Environment.Exit(0);
                    return;
                }
                File.WriteAllText("configuration.txt", JsonSerializer.Serialize(settings, JsonOptions.Options));
            }
        }
        catch (Exception ex)
        {
            File.WriteAllText("Log.txt", $"Error: {ex}");
            Environment.Exit(0);
        }
    }
    private static string? GetPythonDll()
    {
        try
        {
            ProcessStartInfo psi = new()
            {
                FileName = "python.exe",
                Arguments = "-c \"import sys, os; print(os.path.dirname(sys.executable))\"",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            string? output = process?.StandardOutput.ReadLine();
            process?.WaitForExit();
            return output?.Trim();
        }
        catch (Exception ex)
        {
            File.WriteAllText("Log.txt", $"Error: {ex}");
            return null;
        }
    }
    protected override void OnExit(ExitEventArgs e)
    {
        base.OnExit(e);
    }
}
