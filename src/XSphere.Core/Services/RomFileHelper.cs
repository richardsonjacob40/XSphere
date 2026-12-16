namespace XSphere.Services;

public static class RomFileHelper
{
    private static readonly HashSet<string> SupportedExtensions =
    new(StringComparer.OrdinalIgnoreCase)
    {
        // Nintendo
        ".nes", ".sfc", ".smc",
        ".gb", ".gbc", ".gba",
        ".n64", ".z64", ".v64",
        ".nds", ".3ds", ".cia", ".zip", ".7z",

        // Disc-based systems
        ".iso", ".chd", ".cue",
        ".cso", ".pbp", ".wbfs",
        ".rvz", ".gcm", ".gcz",
        ".wia", ".ciso"
    };

    public static bool IsSupported(string fileName)
    {
        return SupportedExtensions.Contains(Path.GetExtension(fileName));
    }

    public static string CleanGameTitle(string filePath)
    {
        var title = Path.GetFileNameWithoutExtension(filePath);

        // Replace common filename separators.
        title = title.Replace('_', ' ').Replace('.', ' ');

        // Remove standard ROM metadata in parentheses.
        title = System.Text.RegularExpressions.Regex.Replace(
            title,
            @"\s*\((?:USA|Europe|Japan|World|Germany|France|Spain|Italy|Australia|Korea|Rev\s*\d+|Revision\s*\d+|En|Fr|De|Es|It|En,Fr,De|En,Fr,De,Es,It)[^)]*\)",
            "",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        // Remove common dump codes and metadata in brackets.
        title = System.Text.RegularExpressions.Regex.Replace(
            title,
            @"\s*\[(?:[A-Z0-9]{4,12}|!|b\d*|a\d*|h\d*|f\d*|t\d*)\]",
            "",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

  // Remove trailing ISO-related filename labels.
title = System.Text.RegularExpressions.Regex.Replace(
    title,
    @"(?:\s|[-_.])+(?:ISOX|ISO\s+X|ISO)(?=\s*$)",
    "",
    System.Text.RegularExpressions.RegexOptions.IgnoreCase);

// Remove ISOX tags, including surrounding parentheses.
title = System.Text.RegularExpressions.Regex.Replace(
    title,
    @"\s*(?:\(\s*ISOX\s*\)|\[\s*ISOX\s*\]|\bISOX\b)",
    "",
    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
// Remove Xbox ISO labels, including bracketed versions.
title = System.Text.RegularExpressions.Regex.Replace(
    title,
    @"\s*(?:\(\s*(?:XISO|ISOX)\s*\)|\[\s*(?:XISO|ISOX)\s*\]|\b(?:XISO|ISOX)\b)",
    "",
    System.Text.RegularExpressions.RegexOptions.IgnoreCase);

// Remove version tags such as (0v2 00).
title = System.Text.RegularExpressions.Regex.Replace(
    title,
    @"\s*\(\s*\d+v\d+\s+\d+\s*\)",
    "",
    System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        // Remove excessive whitespace.
        title = System.Text.RegularExpressions.Regex.Replace(
            title,
            @"\s+",
            " ").Trim();

        return string.IsNullOrWhiteSpace(title)
            ? Path.GetFileNameWithoutExtension(filePath)
            : title;
    }

}
