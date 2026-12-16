using XSphere.Models;

namespace XSphere.Services;

public sealed class RomScanner
{
    public List<Game> ScanFolder(string rootFolder)
    {
        var found = new List<Game>();
        if (!Directory.Exists(rootFolder)) return found;

        var pending = new Stack<string>();
        pending.Push(rootFolder);
        while (pending.Count > 0)
        {
            var current = pending.Pop();
            try
            {
                foreach (var directory in Directory.EnumerateDirectories(current))
                {
                    try
                    {
                        // Avoid following symbolic-link directories into cycles.
                        if ((File.GetAttributes(directory) & FileAttributes.ReparsePoint) == 0)
                            pending.Push(directory);
                    }
                    catch (UnauthorizedAccessException) { /* Skip folders the user cannot access. */ }
                }

                foreach (var file in Directory.EnumerateFiles(current))
                {
                    if (!RomFileHelper.IsSupported(file)) continue;

                    var fullPath = Path.GetFullPath(file);
                    var title = RomFileHelper.CleanGameTitle(file);

                    found.Add(new Game
                    {
                        Title = title,
                        System = ConsoleDetector.Detect(fullPath),
                        FilePath = fullPath
                    });
                }
            }
            catch (UnauthorizedAccessException) { /* Continue scanning other folders. */ }
            catch (IOException) { /* A removable/network drive may disappear during a scan. */ }
        }
        return found;
    }


    private static string GuessSystem(string filePath, string extension)
    {
        var normalizedPath = filePath.Replace('_', ' ').Replace('-', ' ').ToLowerInvariant();
        string[] hints =
        [
            "playstation 3", "ps3", "playstation 2", "ps2", "playstation 1", "ps1", "psx",
            "playstation portable", "psp", "gamecube", "game cube", "wii", "xbox", "switch",
            "nintendo 64", "n64", "super nintendo", "snes", "nes", "game boy advance", "gba",
            "game boy color", "gbc", "game boy", "gb", "nintendo ds", "nds", "3ds"
        ];

        foreach (var hint in hints)
        {
            if (!normalizedPath.Contains(hint, StringComparison.Ordinal)) continue;
            return hint switch
            {
                "playstation 3" or "ps3" => "PlayStation 3",
                "playstation 2" or "ps2" => "PlayStation 2",
                "playstation 1" or "ps1" or "psx" => "PlayStation",
                "playstation portable" or "psp" => "PlayStation Portable",
                "gamecube" or "game cube" => "GameCube",
                "wii" => "Wii",
                "xbox" => "Xbox",
                "switch" => "Nintendo Switch",
                "nintendo 64" or "n64" => "Nintendo 64",
                "super nintendo" or "snes" => "Super Nintendo",
                "nes" => "NES",
                "game boy advance" or "gba" => "Game Boy Advance",
                "game boy color" or "gbc" => "Game Boy Color",
                "game boy" or "gb" => "Game Boy",
                "nintendo ds" or "nds" => "Nintendo DS",
                "3ds" => "Nintendo 3DS",
                _ => "Unknown"
            };
        }

        return extension.ToLowerInvariant() switch
        {
            ".nes" => "NES",
            ".sfc" or ".smc" => "Super Nintendo",
            ".gb" => "Game Boy",
            ".gbc" => "Game Boy Color",
            ".gba" => "Game Boy Advance",
            ".n64" or ".z64" or ".v64" => "Nintendo 64",
            ".nds" => "Nintendo DS",
            ".3ds" or ".cia" => "Nintendo 3DS",
            ".cso" or ".pbp" => "PlayStation Portable",
            _ => "Unknown"
        };
    }
}
