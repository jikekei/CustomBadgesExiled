using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using Exiled.API.Interfaces;

namespace CustomBadgesExiled;

public sealed class PluginConfig : IConfig
{
    [Description("Whether the plugin is enabled.")]
    public bool IsEnabled { get; set; } = true;

    [Description("Whether EXILED debug logs are enabled.")]
    public bool Debug { get; set; }

    [Description("Permission required to use the cb remote admin command.")]
    public string ManagePermission { get; set; } = "custombadges.manage";

    [Description("Optional fallback group name for old setups.")]
    public string LegacyOwnerGroupName { get; set; } = "owner";

    [Description("Storage file for badge data.")]
    public string BadgeFilePath { get; set; } = Path.Combine("Configs", "CustomBadges", "badges.txt");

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
