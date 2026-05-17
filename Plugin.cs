using System.IO;
using System;
using UnityEngine;
using BepInEx;
using BepInEx.Logging;

namespace RoaringKnight;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;

    static string resourcesPath;
    static string imagesPath;
    static string audioPath;
    static string modelsPath;

        
    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

        // Create paths
        var roaringKnightPath = Path.Combine(Paths.PluginPath, "RoaringKnight");
        resourcesPath = Path.Combine(roaringKnightPath, "Resources");
        imagesPath = Path.Combine(resourcesPath, "Images");
        audioPath = Path.Combine(resourcesPath, "Audio");
        modelsPath = Path.Combine(resourcesPath, "Models");
    }

    private void OnLevelWasLoaded(int level)
    {
        if (level == 2)
        {
            LoadLevelExtension();
        }
    }

    private void LoadLevelExtension()
    {

    }
}
