using System;
using CommandSystem;
using Exiled.Permissions.Extensions;

namespace CustomBadgesExiled.Commands;

[CommandHandler(typeof(RemoteAdminCommandHandler))]
public sealed class BadgeCommand : ICommand
{
    public string Command => "cb";

    public string[] Aliases => new[] { "custombadge", "badge" };

    public string Description => "Set or clear a player's custom badge: cb <SteamID> [Title] [Color]";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        PluginConfig? config = Plugin.Instance?.Config;
        if (config is null)
        {
            response = "Plugin configuration is not available.";
            return false;
        }

        if (!HasPermission(sender, config))
        {
            response = $"You need '{config.ManagePermission}' permission to use this command.";
            return false;
        }

        if (arguments.Count == 1)
        {
            string userId = arguments.Array![arguments.Offset];
            BadgeService.RemoveBadge(userId);
            response = $"Removed custom badge for {userId}.";
            return true;
        }

        if (arguments.Count == 3)
        {
            string userId = arguments.Array![arguments.Offset];
            string title = arguments.Array[arguments.Offset + 1];
            string color = arguments.Array[arguments.Offset + 2];

            BadgeService.SetBadge(new TitleInfo
            {
                UserId = userId,
                Title = title,
                Color = color,
            });

            response = $"Set badge for {userId}: '{title}' ({color}).";
            return true;
        }

        response = "Usage: cb <SteamID> [Title] [Color]. Use 1 arg to clear or 3 args to set.";
        return false;
    }

    private static bool HasPermission(ICommandSender sender, PluginConfig config)
    {
        if (sender.CheckPermission(config.ManagePermission))
            return true;

        Exiled.API.Features.Player? player = Exiled.API.Features.Player.Get(sender);
        return player?.Group is not null &&
               string.Equals(player.Group.Name, config.LegacyOwnerGroupName, StringComparison.OrdinalIgnoreCase);
    }
}
