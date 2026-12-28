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
internal class ECCPlugin : BaseUnityPlugin
{
    public static ECCConfig config = OptionsPanelHandler.RegisterModOptions<ECCConfig>();

    public static ManualLogSource logger;

    private void Awake()
    {
        logger = Logger;

        logger.LogInfo($"Patching {PluginInfo.PLUGIN_NAME} ({PluginInfo.PLUGIN_GUID}) v{PluginInfo.PLUGIN_VERSION}...");

        Harmony harmony = new Harmony(PluginInfo.PLUGIN_GUID);
        harmony.PatchAll(Assembly.GetExecutingAssembly());

        logger.LogInfo("Attempting to create example creatures....");

        Examples.ExamplePatcher.PatchExampleCreatures();

        logger.LogInfo($"Finished patching {PluginInfo.PLUGIN_NAME}!");
    }
}