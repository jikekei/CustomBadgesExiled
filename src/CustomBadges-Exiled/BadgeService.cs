using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using MEC;

namespace CustomBadgesExiled;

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
    /// plugin config file, even if the config is reloaded.
    /// </summary>
    private static string StoragePath => BadgeRepository.ResolvePath(_config?.BadgeFilePath);

    public static void Register(PluginConfig config)
    {
        _config = config;
        Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaitingForPlayers;
        Exiled.Events.Handlers.Server.RoundEnded += OnRoundEnded;
        Exiled.Events.Handlers.Player.Verified += OnVerified;
        Exiled.Events.Handlers.Player.Spawned += OnSpawned;
        Exiled.Events.Handlers.Player.Destroying += OnDestroying;

        // Create the storage file (and its folder) right away, and load the cached badges,
        // instead of waiting for the first round to start.
        Log.Info($"Badge storage file: {StoragePath}");
        Reload();
    }

    public static void Unregister()
    {
        Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaitingForPlayers;
        Exiled.Events.Handlers.Server.RoundEnded -= OnRoundEnded;
        Exiled.Events.Handlers.Player.Verified -= OnVerified;
        Exiled.Events.Handlers.Player.Spawned -= OnSpawned;
        Exiled.Events.Handlers.Player.Destroying -= OnDestroying;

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
            player.RankColor = "white";
            player.RankName = string.Empty;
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

            player.RankName = badge.Title;
            if (_config is { RainbowColors.Count: > 0 })
                player.RankColor = _config.RainbowColors[_currentColorIndex % _config.RainbowColors.Count];
            return;
        }

        RainbowPlayers.Remove(player);
        player.RankColor = badge.Color;
        player.RankName = badge.Title;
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

    private static void OnVerified(VerifiedEventArgs ev)
    {
        try
        {
            ApplyBadge(ev.Player);
        }
        catch (Exception e)
        {
            Log.Error($"Failed to apply badge on verify: {e}");
        }
    }

    private static void OnSpawned(SpawnedEventArgs ev)
    {
        Timing.CallDelayed(0.5f, () =>
        {
            if (ev.Player is null || !ev.Player.IsConnected)
                return;

            try
            {
                ApplyBadge(ev.Player);
            }
            catch (Exception e)
            {
                Log.Error($"Failed to apply badge on spawn: {e}");
            }
        });
    }

    private static void OnDestroying(DestroyingEventArgs ev)
    {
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
                if (player is null || !player.IsConnected)
                {
                    RainbowPlayers.RemoveAt(i);
                    continue;
                }

                player.RankColor = color;
            }

            _currentColorIndex = (_currentColorIndex + 1) % _config.RainbowColors.Count;
        }
    }
}
