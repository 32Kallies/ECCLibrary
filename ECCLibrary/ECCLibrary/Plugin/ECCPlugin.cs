using System.Reflection;

namespace ECCLibrary;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", "1.0.0.57")]
#if SUBNAUTICA
[BepInProcess("Subnautica.exe")]
#elif BELOWZERO
[BepInProcess("SubnauticaZero.exe")]
[BepInProcess("Subnautica Below Zero")]
#endif
[BepInDependency("com.lee23.ecclibrary", BepInDependency.DependencyFlags.SoftDependency)] // load after legacy support plugin
internal class ECCPlugin : BaseUnityPlugin
{
    public new static readonly ECCConfig Config = OptionsPanelHandler.RegisterModOptions<ECCConfig>();

    private static bool _initialized;

    // Some mods call functions that log before the plugin awake is called, unfortunately
    private static readonly ManualLogSource PlaceholderLogger = new("ECC Library Legacy Compatibility Logger");

    public new static ManualLogSource Logger // Some mods may access this before it exists
    {
        get => !_initialized ? PlaceholderLogger : field;
        private set;
    }
    
    private void Awake()
    {
        Logger = base.Logger;

        Logger.LogInfo($"Patching {PluginInfo.PLUGIN_NAME} ({PluginInfo.PLUGIN_GUID}) v{PluginInfo.PLUGIN_VERSION}...");

        Harmony harmony = new Harmony(PluginInfo.PLUGIN_GUID);
        harmony.PatchAll(Assembly.GetExecutingAssembly());

        Logger.LogInfo("Attempting to create example creatures....");

        Examples.ExamplePatcher.PatchExampleCreatures();

        Logger.LogInfo($"Finished patching {PluginInfo.PLUGIN_NAME}!");
        
        _initialized = true;
    }
}