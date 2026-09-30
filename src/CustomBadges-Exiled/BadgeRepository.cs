using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Exiled.API.Features;

namespace CustomBadgesExiled;

internal static class BadgeRepository
{
    /// <summary>File name used when the configured path is empty.</summary>
    public const string DefaultFileName = "badges.txt";

    /// <summary>
    /// Turns the configured badge path into an absolute path.
    /// Relative paths are resolved against the plugin config directory (EXILED/Configs),
    /// so by default the badge file lives next to the plugin's .yml config.
    /// </summary>
    public static string ResolvePath(string? configuredPath)
    {
        string path = string.IsNullOrWhiteSpace(configuredPath)
            ? DefaultFileName
            : configuredPath!.Trim();

        try
        {
            return Path.IsPathRooted(path)
                ? Path.GetFullPath(path)
                : Path.GetFullPath(Path.Combine(Plugin.ConfigDirectory, path));
        }
        catch (Exception e)
        {
            Log.Warn($"Could not normalise badge path '{path}', falling back to the default: {e.Message}");
            return Path.Combine(Plugin.ConfigDirectory, DefaultFileName);
        }
    }

    /// <summary>
    /// Makes sure the storage directory and file exist.
    /// Never throws: returns false after logging when the location cannot be created,
    /// so a missing badge file can not break a round.
    /// </summary>
    public static bool EnsureStorage(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            Log.Error("Badge storage path is empty - badge data will not be persisted.");
            return false;
        }

        try
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            if (!File.Exists(filePath))
                File.WriteAllText(filePath, string.Empty);

            return true;
        }
        catch (Exception e)
        {
            Log.Error($"Failed to create the badge storage file '{filePath}': {e}");
            return false;
        }
    }

    public static List<TitleInfo> ReadAll(string filePath)
    {
        var result = new List<TitleInfo>();

        if (!EnsureStorage(filePath))
            return result;

        string[] lines;
        try
        {
            lines = File.ReadAllLines(filePath);
        }
        catch (Exception e)
        {
            Log.Error($"Failed to read the badge file '{filePath}': {e}");
            return result;
        }

        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split(new[] { ';' }, 3, StringSplitOptions.None);
            if (parts.Length != 3)
            {
                Log.Warn($"Skipped malformed badge line: {line}");
                continue;
            }

            result.Add(new TitleInfo
            {
                UserId = parts[0].Trim(),
                Title = parts[1].Trim(),
                Color = parts[2].Trim(),
            });
        }

        return result;
    }

    public static bool SaveAll(string filePath, IEnumerable<TitleInfo> badges)
    {
        if (!EnsureStorage(filePath))
            return false;

        try
        {
            File.WriteAllLines(filePath, badges.Select(x => $"{x.UserId};{x.Title};{x.Color}"));
            return true;
        }
        catch (Exception e)
        {
            Log.Error($"Failed to write the badge file '{filePath}': {e}");
            return false;
        }
    }

    public static void Upsert(string filePath, TitleInfo badge)
    {
        var badges = ReadAll(filePath);
        badges.RemoveAll(x => string.Equals(x.UserId, badge.UserId, StringComparison.OrdinalIgnoreCase));
        badges.Add(badge);
        SaveAll(filePath, badges);
    }

    public static bool Delete(string filePath, string userId)
    {
        var badges = ReadAll(filePath);
        int removed = badges.RemoveAll(x => string.Equals(x.UserId, userId, StringComparison.OrdinalIgnoreCase));
        if (removed == 0)
            return false;

        return SaveAll(filePath, badges);
    }
}
