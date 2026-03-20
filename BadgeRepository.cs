using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Exiled.API.Features;

namespace CustomBadgesExiled;

internal static class BadgeRepository
{
    public static List<TitleInfo> ReadAll(string filePath)
    {
        EnsureStorage(filePath);

        var result = new List<TitleInfo>();
        foreach (string rawLine in File.ReadAllLines(filePath))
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

    public static void SaveAll(string filePath, IEnumerable<TitleInfo> badges)
    {
        EnsureStorage(filePath);
        File.WriteAllLines(filePath, badges.Select(x => $"{x.UserId};{x.Title};{x.Color}"));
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
        SaveAll(filePath, badges);
        return removed > 0;
    }

    private static void EnsureStorage(string filePath)
    {
        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        if (!File.Exists(filePath))
            File.WriteAllText(filePath, string.Empty);
    }
}
