using System.Windows;
using System.Windows.Media;

namespace Globomantics.UI.WPF;

public sealed class Theme
{
    private static ResourceDictionary? _resourceDictionary;

    internal static ResourceDictionary ResourceDictionary
    {
        get
        {
            if (_resourceDictionary is not null)
            {
                return _resourceDictionary;
            }

            _resourceDictionary = new ResourceDictionary();
            LoadThemeType(ThemeType.Light);
            return _resourceDictionary;
        }
    }

    public static ThemeType ThemeType { get; set; } = ThemeType.Light;

    public static void LoadThemeType(ThemeType type)
    {
        ThemeType = type;

        SetResource(nameof(ThemeResourceKey.ControlDisabledOpacity), 0.4d);
        SetResource(nameof(ThemeResourceKey.ControlDefaultBorder), new SolidColorBrush(ColorFromHex("#FFC12B68")));
        SetResource(nameof(ThemeResourceKey.ControlMouseOverBorder), new SolidColorBrush(ColorFromHex("#FFA53289")));
        SetResource(nameof(ThemeResourceKey.ControlFocusBorder), new SolidColorBrush(ColorFromHex("#FF833AB4")));
        SetResource(nameof(ThemeResourceKey.ListMouseOverBackground), new SolidColorBrush(ColorFromHex("#22833AB4")));
        SetResource(nameof(ThemeResourceKey.ListMouseOverBorder), new SolidColorBrush(ColorFromHex("#FFA53289")));
        SetResource(nameof(ThemeResourceKey.ListSelectedBackground), new SolidColorBrush(ColorFromHex("#FF833AB4")));
        SetResource(nameof(ThemeResourceKey.ListSelectedBorder), new SolidColorBrush(ColorFromHex("#FFA53289")));
        SetResource(nameof(ThemeResourceKey.ListSelectedForeground), new SolidColorBrush(ColorFromHex("#FFFFFFFF")));
        SetResource(nameof(ThemeResourceKey.WindowBorder), new SolidColorBrush(ColorFromHex("#FF616D7B")));
        SetResource(nameof(ThemeResourceKey.WindowActiveBorder), new SolidColorBrush(ColorFromHex("#FF833AB4")));
        SetResource(nameof(ThemeResourceKey.WindowControlMouseOverBackground), new SolidColorBrush(ColorFromHex("#FF000000")));
        SetResource(nameof(ThemeResourceKey.WindowHeaderBackground), GetWindowHeaderGradient());
        SetResource(nameof(ThemeResourceKey.WindowHeaderForeground), new SolidColorBrush(ColorFromHex("#FFFFFFFF")));

        switch (type)
        {
            case ThemeType.Light:
                SetResource(nameof(ThemeResourceKey.ContentBackground), new SolidColorBrush(ColorFromHex("#FFFFFFFF")));
                SetResource(nameof(ThemeResourceKey.ContentForeground), new SolidColorBrush(ColorFromHex("#FF3F3F3F")));
                SetResource(nameof(ThemeResourceKey.ControlForeground), new SolidColorBrush(ColorFromHex("#FF3F3F3F")));
                SetResource(nameof(ThemeResourceKey.ControlBackground), new SolidColorBrush(ColorFromHex("#FFDBE0E4")));
                SetResource(nameof(ThemeResourceKey.ControlBorder), new SolidColorBrush(ColorFromHex("#FF8192A1")));
                SetResource(nameof(ThemeResourceKey.ControlContentBackground), new SolidColorBrush(ColorFromHex("#FFFFFFFF")));
                SetResource(nameof(ThemeResourceKey.ControlHighlightBackground), new SolidColorBrush(ColorFromHex("#77833AB4")));
                SetResource(nameof(ThemeResourceKey.ControlMouseOverBackground), new SolidColorBrush(ColorFromHex("#FFEDEFF2")));
                SetResource(nameof(ThemeResourceKey.ControlPressedBackground), new SolidColorBrush(ColorFromHex("#FFBFC2C4")));
                SetResource(nameof(ThemeResourceKey.ControlPressedBorder), new SolidColorBrush(ColorFromHex("#FF3CC0FF")));
                SetResource(nameof(ThemeResourceKey.GlyphForeground), new SolidColorBrush(ColorFromHex("#FF646769")));
                SetResource(nameof(ThemeResourceKey.GroupBoxHeaderBorder), new SolidColorBrush(ColorFromHex("#FFA53289")));
                SetResource(nameof(ThemeResourceKey.GroupBoxHeaderForeground), new SolidColorBrush(ColorFromHex("#FFA53289")));
                break;

            case ThemeType.Dark:
                SetResource(nameof(ThemeResourceKey.ContentBackground), new SolidColorBrush(ColorFromHex("#FF222529")));
                SetResource(nameof(ThemeResourceKey.ContentForeground), new SolidColorBrush(ColorFromHex("#FFF4F6F9")));
                SetResource(nameof(ThemeResourceKey.ControlForeground), new SolidColorBrush(ColorFromHex("#FFF4F6F9")));
                SetResource(nameof(ThemeResourceKey.ControlBackground), new SolidColorBrush(ColorFromHex("#FF2D3136")));
                SetResource(nameof(ThemeResourceKey.ControlBorder), new SolidColorBrush(ColorFromHex("#FF616D7B")));
                SetResource(nameof(ThemeResourceKey.ControlContentBackground), new SolidColorBrush(ColorFromHex("#FF1C1E22")));
                SetResource(nameof(ThemeResourceKey.ControlHighlightBackground), new SolidColorBrush(ColorFromHex("#FF833AB4")));
                SetResource(nameof(ThemeResourceKey.ControlMouseOverBackground), new SolidColorBrush(ColorFromHex("#FF4C525E")));
                SetResource(nameof(ThemeResourceKey.ControlPressedBackground), new SolidColorBrush(ColorFromHex("#FF222529")));
                SetResource(nameof(ThemeResourceKey.ControlPressedBorder), new SolidColorBrush(ColorFromHex("#FF00ACE0")));
                SetResource(nameof(ThemeResourceKey.GlyphForeground), new SolidColorBrush(ColorFromHex("#FFEBECED")));
                SetResource(nameof(ThemeResourceKey.GroupBoxHeaderBorder), new SolidColorBrush(ColorFromHex("#FFBF399E")));
                SetResource(nameof(ThemeResourceKey.GroupBoxHeaderForeground), new SolidColorBrush(ColorFromHex("#FFBF399E")));
                break;
        }
    }

    private static LinearGradientBrush GetWindowHeaderGradient() => new()
    {
        StartPoint = new Point(0, 0.5),
        EndPoint = new Point(1, 0.5),
        GradientStops =
        [
            new GradientStop { Offset = 0, Color = ColorFromHex("#FF833AB4") },
            new GradientStop { Offset = 1, Color = ColorFromHex("#FFFD1D1D") }
        ]
    };

    public static object? GetResource(ThemeResourceKey resourceKey)
    {
        var key = resourceKey.ToString();
        return ResourceDictionary.Contains(key) ? ResourceDictionary[key] : null;
    }

    internal static void SetResource(object key, object resource) =>
        ResourceDictionary[key] = resource;

    internal static Color ColorFromHex(string colorHex) =>
        ColorConverter.ConvertFromString(colorHex) is Color color ? color : Colors.Transparent;
}
