using Avalonia;

namespace XSphere.Android.Views;

internal static class MobileUi
{
    public const double MinimumTouchTarget = 48;
    public const double ActionButtonHeight = 56;
    public const double MenuButtonHeight = 64;
    public const double GameCardHeight = 64;

    public const double PageSpacing = 16;
    public const double CardSpacing = 8;
    public const double CompactSpacing = 4;

    public const double WideLayoutThreshold = 600;

    public static Thickness PageMargin => new(12);
    public static Thickness CardPadding => new(12);
    public static Thickness MenuButtonMargin => new(6);

    public static CornerRadius CardCornerRadius => new(8);
}
