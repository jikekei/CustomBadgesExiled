using System;
using CommandSystem;
using LabApi.Features.Permissions;
using LabApi.Features.Wrappers;

namespace CustomBadgesLabAPI.Commands;

/// <summary>
/// Registered automatically by LabAPI: PluginLoader calls plugin.RegisterCommands() right before
/// Enable(), which scans the plugin assembly for ICommand types carrying this attribute.
/// </summary>
[CommandHandler(typeof(RemoteAdminCommandHandler))]
public sealed class BadgeCommand : ICommand
{
    public string Command => "cb";

    public string[] Aliases => new[] { "custombadge", "badge" };

    public string Description => "Set or clear a player's custom badge: cb <SteamID> [Title] [Color]";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        PluginConfig? config = Main.Instance?.Config;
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
        if (sender.HasPermission(config.ManagePermission))
            return true;

        // UserGroup is a public-field class from Assembly-CSharp; Name is the group's name.
        UserGroup? group = Player.Get(sender)?.UserGroup;
        return group is not null &&
               string.Equals(group.Name, config.LegacyOwnerGroupName, StringComparison.OrdinalIgnoreCase);
    }
}
