
using XSphere.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace XSphere.Services;

public static class GameGrouping
{
    public static List<Game> SelectPreferredGames(IEnumerable<Game> games)
    {
        return SelectPreferredGames(
            games,
            g => File.Exists(g.FilePath),
            g => ConsoleDetector.Detect(g.FilePath),
            g => g.FilePath,
            g => PathDepth(g.FilePath));
    }

    public static List<Game> SelectPreferredGames(
        IEnumerable<Game> games,
        Func<Game, bool> fileExists,
        Func<Game, string> detectSystem,
        Func<Game, string> fileName,
        Func<Game, int> folderDepth)
    {
        return games
           .Where(fileExists)
           .GroupBy(g => (
                System: detectSystem(g),
                Title: NormalizeTitle(g.Title)
            ))
            .Select(group =>
            {
                var preferred = group
                    .OrderBy(g => FilePriority(fileName(g)))
                    .ThenBy(folderDepth)
                    .ThenBy(g => g.FilePath,
                        StringComparer.OrdinalIgnoreCase)
                    .First();

                // Update the displayed console using its ROM folder.
                preferred.System = group.Key.System;

                return preferred;
            })
            .OrderBy(g => g.Title,
                StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static string NormalizeTitle(string title)
    {
        var normalized = title.Trim();

        // Remove the format suffix from Xbox XISO filenames.
        normalized = Regex.Replace(
            normalized,
            @"\s+xiso$",
            "",
            RegexOptions.IgnoreCase);

        return normalized.ToLowerInvariant();
    }

    private static int FilePriority(string path)
    {
        var extension = Path.GetExtension(path).ToLowerInvariant();

        return extension switch
        {
            ".iso" or ".rvz" or ".gcm" or ".chd" => 0,
            ".gcz" or ".cso" or ".ciso" => 1,
            ".zip" or ".7z" => 3,
            _ => 2
        };
    }

    private static int PathDepth(string path)
    {
        return path.Replace('\\', '/')
            .Count(c => c == '/');
    }
}
   
