using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace ECCLibrary;

[Menu("ECCLibrary")]
internal class ECCConfig : ConfigFile
{
    [Toggle("Example shark can spawn",
        Tooltip = "If checked, the shark creature from the ECC Library example mod will spawn. Restart required.")]
    public bool EnableExampleShark;
    
    #if SUBNAUTICA
    [Toggle("Enable in-place creature rotation fix",
        Tooltip = "If enabled, creatures can rotate in-place instead of their rotation being locked while idle.")]
    public bool EnableCreatureRotationFix = true;
    #endif
}