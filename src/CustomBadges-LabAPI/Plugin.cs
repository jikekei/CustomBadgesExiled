using System;
using System.IO;
using LabApi.Features;
using LabApi.Features.Console;
using LabApi.Loader;
using LabApi.Loader.Features.Paths;
using LabApi.Loader.Features.Plugins;

namespace CustomBadgesLabAPI;

public sealed class Main : Plugin<PluginConfig>
{
    public static Main? Instance { get; private set; }

    public override string Name => "CustomBadges-LabAPI";

    public override string Description =>
        "Assigns a custom badge (rank text + color) to players by UserId, with rainbow support.";

    public override string Author => "jikekei";

    public override Version Version => new(1, 1, 1);

    public override Version RequiredApiVersion { get; } = new(LabApiProperties.CompiledVersion);

    /// <summary>
    /// Gets the folder that holds this plugin's config file, i.e.
    /// <c>LabAPI/configs/&lt;port&gt;/CustomBadgesLabAPI</c>.
    /// Relative data paths - like the badge storage file - are resolved against it, so they end
    /// up next to config.yml instead of wherever the server's working directory happens to be.
    /// </summary>
    public static string ConfigDirectory
    {
        get
        {
            try
            {
                Main? instance = Instance;
                if (instance is not null)
                {
                    // LoadConfigs() uses the same (non-global) overload, so this is the folder
                    // that actually contains our config.yml.
                    return instance.GetConfigDirectory().FullName;
                }
            }
            catch (Exception e)
            {
                Logger.Warn($"Could not resolve the plugin config directory: {e.Message}");
            }

            return PathManager.Configs.FullName;
        }
    }

    public override void Enable()
    {
        Instance = this;

        // Commands are NOT registered here: PluginLoader calls plugin.RegisterCommands()
        // automatically, right before Enable(), and unregisters them again on disable.
        BadgeService.Register(Config);
    }

    public override void Disable()
    {
        BadgeService.Unregister();
        Instance = null;
    }
}
