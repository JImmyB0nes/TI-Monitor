namespace TIMonitor;

public static class ThemeService
{
    public static bool IsDark { get; private set; }

    public static void ApplyTheme(bool dark)
    {
        IsDark = dark;
        var resources = System.Windows.Application.Current.Resources;

        // Leitstand: ruhige, flache Flaechen, Tuerkis als einziger Akzent, Statusfarben als LEDs.
        var palette = dark ? Dark : Light;
        foreach (var (key, hex) in palette)
            SetBrush(resources, key, hex);
    }

    private static readonly (string Key, string Hex)[] Dark =
    [
        ("WindowBackground", "#0B0F14"),
        ("CardBackground", "#0E141B"),
        ("TextMain", "#E2E8F0"),
        ("TextMuted", "#8B98A9"),
        ("BorderSubtle", "#1E2732"),
        ("ChipBackground", "#151C25"),
        ("AccentButtonBackground", "#14B8A6"),
        ("AccentButtonForeground", "#042F2E"),
        ("AccentButtonHoverBackground", "#2DD4BF"),
        ("AccentButtonPressedBackground", "#0D9488"),
        ("MessageChipBackground", "#1C1608"),
        ("MessageChipForeground", "#FBBF24"),
        ("ButtonBackground", "#111821"),
        ("ButtonForeground", "#CBD5E1"),
        ("ButtonBorder", "#2B3644"),
        ("ButtonHoverBackground", "#18212C"),
        ("ButtonPressedBackground", "#212B37"),
        ("ScrollBarTrackBackground", "#0B0F14"),
        ("ScrollBarThumbBackground", "#2B3644"),
        ("ScrollBarThumbHoverBackground", "#3B4757"),
        ("ScrollBarThumbPressedBackground", "#526073"),
        ("StatusOk", "#22C55E"),
        ("StatusPartial", "#F59E0B"),
        ("StatusOutage", "#EF4444"),
        ("StatusMaintenance", "#38BDF8"),
        ("StatusOkSurface", "#0D1C14"),
        ("StatusOkBorder", "#166534"),
        ("StatusPartialSurface", "#1C1608"),
        ("StatusPartialBorder", "#78350F"),
        ("StatusOutageSurface", "#200E10"),
        ("StatusOutageBorder", "#7F1D1D"),
        ("StatusMaintenanceSurface", "#0B1A25"),
        ("StatusMaintenanceBorder", "#075985"),
        ("StatusEmpty", "#334155"),
        ("AppIconCircleBackground", "#123B39"),
        ("AppIconForeground", "#5EEAD4"),
        ("HeaderBackground", "#0E141B"),
    ];

    private static readonly (string Key, string Hex)[] Light =
    [
        ("WindowBackground", "#F1F4F7"),
        ("CardBackground", "#FFFFFF"),
        ("TextMain", "#0F172A"),
        ("TextMuted", "#5B6778"),
        ("BorderSubtle", "#DDE3EA"),
        ("ChipBackground", "#EEF2F5"),
        ("AccentButtonBackground", "#0F766E"),
        ("AccentButtonForeground", "#FFFFFF"),
        ("AccentButtonHoverBackground", "#115E59"),
        ("AccentButtonPressedBackground", "#134E4A"),
        ("MessageChipBackground", "#FFF7ED"),
        ("MessageChipForeground", "#C2410C"),
        ("ButtonBackground", "#FFFFFF"),
        ("ButtonForeground", "#334155"),
        ("ButtonBorder", "#CBD5E1"),
        ("ButtonHoverBackground", "#F1F5F9"),
        ("ButtonPressedBackground", "#E2E8F0"),
        ("ScrollBarTrackBackground", "#F1F4F7"),
        ("ScrollBarThumbBackground", "#CBD5E1"),
        ("ScrollBarThumbHoverBackground", "#94A3B8"),
        ("ScrollBarThumbPressedBackground", "#64748B"),
        // Hell: dunklere Stufen, damit Statusschrift auf getoenten Flaechen 4,5:1 erreicht.
        ("StatusOk", "#15803D"),
        ("StatusPartial", "#B45309"),
        ("StatusOutage", "#B91C1C"),
        ("StatusMaintenance", "#0369A1"),
        ("StatusOkSurface", "#F0FDF4"),
        ("StatusOkBorder", "#BBF7D0"),
        ("StatusPartialSurface", "#FFFBEB"),
        ("StatusPartialBorder", "#FDE68A"),
        ("StatusOutageSurface", "#FEF2F2"),
        ("StatusOutageBorder", "#FECACA"),
        ("StatusMaintenanceSurface", "#F0F9FF"),
        ("StatusMaintenanceBorder", "#BAE6FD"),
        ("StatusEmpty", "#CBD5E1"),
        ("AppIconCircleBackground", "#CCFBF1"),
        ("AppIconForeground", "#0F766E"),
        ("HeaderBackground", "#FFFFFF"),
    ];

    private static void SetBrush(
        System.Windows.ResourceDictionary resources,
        string key,
        string hex)
    {
        var color = (System.Windows.Media.Color)
            System.Windows.Media.ColorConverter.ConvertFromString(hex)!;

        if (resources.Contains(key) &&
            resources[key] is System.Windows.Media.SolidColorBrush existing &&
            !existing.IsFrozen)
        {
            existing.Color = color;
        }
        else
        {
            resources[key] = new System.Windows.Media.SolidColorBrush(color);
        }
    }
}
