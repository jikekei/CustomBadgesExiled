using System;
using System.Collections.Generic;
using System.Linq;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.Handlers;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using MEC;

namespace CustomBadgesLabAPI;

internal static class BadgeService
{
    private static readonly List<Player> RainbowPlayers = new();
    private static readonly List<TitleInfo> CachedBadges = new();
    private static CoroutineHandle _rainbowLoop;
    private static PluginConfig? _config;
    private static int _currentColorIndex;

    /// <summary>
    /// Absolute path of the badge storage file. Resolved on every access so that a
    /// relative <see cref="PluginConfig.BadgeFilePath"/> always points next to the
    /// plugin config file.
    /// </summary>
    private static string StoragePath => BadgeRepository.ResolvePath(_config?.BadgeFilePath);

    public static void Register(PluginConfig config)
    {
        _config = config;

        ServerEvents.WaitingForPlayers += OnWaitingForPlayers;
        ServerEvents.RoundEnded += OnRoundEnded;
        PlayerEvents.Joined += OnJoined;
        PlayerEvents.Spawned += OnSpawned;
        PlayerEvents.Left += OnLeft;

        // Create the storage file (and its folder) right away, and load the cached badges,
        // instead of waiting for the first round to start.
        Logger.Info($"Badge storage file: {StoragePath}");
        Reload();
    }

    public static void Unregister()
    {
        ServerEvents.WaitingForPlayers -= OnWaitingForPlayers;
        ServerEvents.RoundEnded -= OnRoundEnded;
        PlayerEvents.Joined -= OnJoined;
        PlayerEvents.Spawned -= OnSpawned;
        PlayerEvents.Left -= OnLeft;

        Timing.KillCoroutines(_rainbowLoop);
        RainbowPlayers.Clear();
        CachedBadges.Clear();
        _currentColorIndex = 0;
        _config = null;
    }

    public static void Reload()
    {
        if (_config is null)
            return;

        CachedBadges.Clear();
        CachedBadges.AddRange(BadgeRepository.ReadAll(StoragePath));
    }

    public static void RemoveBadge(string userId)
    {
        if (_config is null)
            return;

        BadgeRepository.Delete(StoragePath, userId);
        Reload();

        foreach (Player player in Player.List.Where(x => x.UserId == userId))
        {
            RainbowPlayers.Remove(player);
            player.GroupColor = "white";
            player.GroupName = string.Empty;
        }
    }

    public static void SetBadge(TitleInfo badge)
    {
        if (_config is null)
            return;

        BadgeRepository.Upsert(StoragePath, badge);
        Reload();

        foreach (Player player in Player.List.Where(x => x.UserId == badge.UserId))
            ApplyBadge(player);
    }

    /// <summary>
    /// Applies the stored badge to a player.
    /// LabAPI's <see cref="Player.GroupName"/> / <see cref="Player.GroupColor"/> are the badge text
    /// and colour shown above the nickname (they map to ServerRoles Network_myText / Network_myColor),
    /// i.e. the equivalent of EXILED's Player.RankName / Player.RankColor.
    /// </summary>
    public static void ApplyBadge(Player player)
    {
        TitleInfo? badge = CachedBadges.FirstOrDefault(x => x.UserId == player.UserId);
        if (badge is null)
            return;

        bool rainbow = string.Equals(badge.Color, "rainbow", StringComparison.OrdinalIgnoreCase);
        if (rainbow)
        {
            if (!RainbowPlayers.Contains(player))
                RainbowPlayers.Add(player);

            player.GroupName = badge.Title;
            if (_config is { RainbowColors.Count: > 0 })
                player.GroupColor = _config.RainbowColors[_currentColorIndex % _config.RainbowColors.Count];
            return;
        }

        RainbowPlayers.Remove(player);
        player.GroupColor = badge.Color;
        player.GroupName = badge.Title;
    }

    private static void OnWaitingForPlayers()
    {
        Reload();
        RainbowPlayers.Clear();
        _currentColorIndex = 0;
        Timing.KillCoroutines(_rainbowLoop);
        _rainbowLoop = Timing.RunCoroutine(RainbowLoop());
    }

    private static void OnRoundEnded(RoundEndedEventArgs _)
    {
        RainbowPlayers.Clear();
        CachedBadges.Clear();
        _currentColorIndex = 0;
        Timing.KillCoroutines(_rainbowLoop);
    }

    private static void OnJoined(PlayerJoinedEventArgs ev)
    {
        try
        {
            ApplyBadge(ev.Player);
        }
        catch (Exception e)
        {
            Logger.Error($"Failed to apply badge on join: {e}");
        }
    }

    private static void OnSpawned(PlayerSpawnedEventArgs ev)
    {
        // Capture the player before delaying: the event args object must not be touched
        // once the handler has returned.
        Player player = ev.Player;

        Timing.CallDelayed(0.5f, () =>
        {
            if (player is null || player.IsDestroyed)
                return;

            try
            {
                ApplyBadge(player);
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to apply badge on spawn: {e}");
            }
        });
    }

    private static void OnLeft(PlayerLeftEventArgs ev)
    {
        // LabAPI has no Player.Destroying event; Left is the equivalent cleanup hook.
        RainbowPlayers.Remove(ev.Player);
    }

    private static IEnumerator<float> RainbowLoop()
    {
        while (true)
        {
            float delay = Math.Max(0.1f, _config?.RainbowInterval ?? 1f);
            yield return Timing.WaitForSeconds(delay);

            if (_config is null || _config.RainbowColors.Count == 0 || RainbowPlayers.Count == 0)
                continue;

            string color = _config.RainbowColors[_currentColorIndex % _config.RainbowColors.Count];
            for (int i = RainbowPlayers.Count - 1; i >= 0; i--)
            {
                Player player = RainbowPlayers[i];
                if (player is null || player.IsDestroyed)
                {
                    RainbowPlayers.RemoveAt(i);
                    continue;
                }

                player.GroupColor = color;
            }

            _currentColorIndex = (_currentColorIndex + 1) % _config.RainbowColors.Count;
        }
    }
}
