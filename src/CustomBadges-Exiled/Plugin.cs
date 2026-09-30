using System;
using System.IO;
using Exiled.API.Features;

namespace CustomBadgesExiled;

public sealed class Plugin : Exiled.API.Features.Plugin<PluginConfig>
{
    public static Plugin? Instance { get; private set; }

    public override string Author => "jikekei";

    public override string Name => "CustomBadges-Exiled";

    public override string Prefix => "custombadges";

    public override Version Version => new(1, 1, 0);

    public override Version RequiredExiledVersion => new(9, 0, 0);

    /// <summary>
    /// Gets the directory that holds this plugin's config file (normally EXILED/Configs).
    /// Relative data paths - like the badge storage file - are resolved against it, so they
    /// end up next to the plugin config instead of wherever the server's working directory is.
    /// </summary>
    public static string ConfigDirectory
    {
        get
        {
            // ConfigPath is the exact file EXILED loaded (or would load) for this plugin, so the
            // directory holding it is guaranteed to exist and to be writable.
            try
            {
                string? configPath = Instance?.ConfigPath;
                if (!string.IsNullOrWhiteSpace(configPath))
                {
                    string? directory = Path.GetDirectoryName(configPath);
                    if (!string.IsNullOrWhiteSpace(directory))
                        return directory!;
                }
            }
            catch (Exception e)
            {
                Log.Warn($"Could not resolve the config directory from ConfigPath: {e.Message}");
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(Paths.Configs))
                    return Paths.Configs;
            }
            catch
            {
                // Paths is not initialised yet - fall through to the application folder below.
            }

            return AppDomain.CurrentDomain.BaseDirectory;
        }
    }

    public override void OnEnabled()
    {
        Instance = this;
        BadgeService.Register(Config);
        base.OnEnabled();
    }

    public override void OnDisabled()
    {
        BadgeService.Unregister();
        Instance = null;
        base.OnDisabled();
    }
}
