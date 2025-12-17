using Globomantics.UI.WPF.Controls;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Globomantics.UI.WPF.Converters
{
    public class XamlImageKeyToImageSourceConverter : MarkupExtension, IValueConverter
    {
        private static XamlImageKeyToImageSourceConverter? converter;

        public double Height { get; set; } = 16;
        public double Width { get; set; } = 16;
        public string ForegroundResourceKey { get; set; } = "GlyphForeground";
        public XamlImageKeyToImageSourceConverter()
        {
        }

        public XamlImageKeyToImageSourceConverter(string foregroundResourceKey, double height, double width)
        {
            ForegroundResourceKey = foregroundResourceKey;
            Height = height;
            Width = width;
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var keyParsed = Enum.TryParse(ForegroundResourceKey, out ThemeResourceKey foregroundThemeResourceKey);
            if (value is not string templateKey || !keyParsed) return null;
            var template = Application.Current.TryFindResource(templateKey) as ControlTemplate;
            var foreground = Theme.GetResource(foregroundThemeResourceKey) as Brush;
            if (template == null || foreground == null) return null;
            var element = new XamlImage()
            {
                Template = template,
                Foreground = foreground,
                Height = Height,
                Width = Width
            };

            element.Measure(new Size(Width, Height));
            element.Arrange(new Rect(new Size(Width, Height)));
            var dpiScale = VisualTreeHelper.GetDpi(element);
            var rtb = new RenderTargetBitmap((int)element.ActualWidth, (int)element.ActualHeight,
                dpiScale.PixelsPerInchX, dpiScale.PixelsPerInchY, PixelFormats.Pbgra32);
            rtb.Render(element);
            return rtb;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }

        public override object? ProvideValue(IServiceProvider serviceProvider)
        {
            return converter ?? (converter = new XamlImageKeyToImageSourceConverter(ForegroundResourceKey, Height, Width));
        }
    }
}
