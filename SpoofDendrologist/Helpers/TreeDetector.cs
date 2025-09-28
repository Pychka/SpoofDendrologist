using Python.Runtime;
using SpoofDendrologist.Models;
using System.IO;

namespace SpoofDendrologist.Helpers;

internal class TreeDetector : IDisposable
{
    dynamic? pythonModule;
    private readonly Settings settings; 
    public TreeDetector(Settings settings)
    {
        this.settings = settings;
        Runtime.PythonDLL = settings.PythonPath;
        PythonEngine.Initialize();
    }
    public async Task<(bool success, string resultDir)> DetectTrees(string modelPath, string imagePath)
    {
        using (Py.GIL())
        {
            try
            {
                if (pythonModule == null)
                {
                    dynamic sys = Py.Import("sys");
                    string currentDirectory = Directory.GetCurrentDirectory();
                    sys.path.append(currentDirectory);

                    pythonModule = Py.Import(settings.ModulePath);
                }

                dynamic result = pythonModule.perform_detection(
                    modelPath.ToPython(),
                    imagePath.ToPython(),
                    settings.SavePath.ToPython()
                );

                bool success = result[0];
                string resultDir = result[1].ToString();

                return (success, resultDir);
            }
            catch (PythonException ex)
            {
                await File.WriteAllTextAsync("Log.txt", $"Python error: {ex.Message}");
                return (false, string.Empty);
            }
            catch (Exception ex)
            {
                await File.WriteAllTextAsync("Log.txt", $"Error: {ex.Message}");
                return (false, string.Empty);
            }
        }
    }

    public void Dispose()
    {
        PythonEngine.Shutdown();
    }
}
