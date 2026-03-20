using System;
namespace CustomBadgesExiled;

public sealed class Plugin : Exiled.API.Features.Plugin<PluginConfig>
{
    public static Plugin? Instance { get; private set; }

    public override string Author => "YourName";

    public override string Name => "CustomBadgesExiled";

    public override string Prefix => "custombadges";

    public override Version Version => new(1, 0, 0);

    public override Version RequiredExiledVersion => new(9, 0, 0);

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
