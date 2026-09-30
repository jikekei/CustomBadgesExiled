using System.Collections.Generic;
using System.ComponentModel;

namespace CustomBadgesLabAPI;

public sealed class PluginConfig
{
    [Description("Permission required to use the cb remote admin command.")]
    public string ManagePermission { get; set; } = "custombadges.manage";

    [Description("Optional fallback group name for old setups.")]
    public string LegacyOwnerGroupName { get; set; } = "owner";

    [Description("Storage file for badge data. A relative path is resolved against this plugin's config folder, so the default 'badges.txt' is created right next to config.yml. Use an absolute path to store it somewhere else.")]
    public string BadgeFilePath { get; set; } = "badges.txt";

    [Description("Seconds between rainbow color updates.")]
    public float RainbowInterval { get; set; } = 1f;

    [Description("Colors used for rainbow badges.")]
    public List<string> RainbowColors { get; set; } = new()
    {
        "cyan",
        "tomato",
        "silver",
        "magenta",
        "brown",
        "light_green",
        "deep_pink",
        "crimson",
        "pumpkin",
        "yellow",
        "red",
        "green",
        "pink",
        "aqua",
        "white",
        "orange",
        "mint",
    };
}
