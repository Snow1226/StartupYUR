using IPA;
using IPA.Loader;
using IpaLogger = IPA.Logging.Logger;
using System;
using System.Diagnostics;

namespace StartupYUR;

[Plugin(RuntimeOptions.DynamicInit)]
internal class Plugin
{
    internal static IpaLogger Log { get; private set; } = null!;

    private static string _appId = "1188920";
    private static string _steamUrl = $"steam://run/{_appId}";   

    [Init]
    public Plugin(IpaLogger ipaLogger, PluginMetadata pluginMetadata)
    {
        Log = ipaLogger;
        Log.Info($"{pluginMetadata.Name} {pluginMetadata.HVersion} initialized.");
    }

    [OnStart]
    public void OnApplicationStart()
    {
        try
        {
            if (IsSteamAppRunning("YUR.Fit.Windows.Service"))
            {
                Log.Notice($"YUR Already Running");
            }
            else
            {
                Process.Start(new ProcessStartInfo(_steamUrl) { UseShellExecute = true });
                Log.Notice($"YUR started at {_steamUrl}");
            }
        }
        catch (Exception e)
        {
            Log.Error("Error not proccess YUR" + e.Message);
        }
    }

    [OnExit]
    public void OnApplicationQuit()
    {
    }
    
    public static bool IsSteamAppRunning(string processName)
    {
        Process[] processes = Process.GetProcessesByName(processName);
        return processes.Length > 0;
    }
}