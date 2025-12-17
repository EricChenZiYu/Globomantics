using System.Windows;

namespace Globomantics.UI.WPF
{
    public sealed class ThemeResourceExtension : DynamicResourceExtension
    {
        public ThemeResourceExtension()
        {
        }

        public ThemeResourceExtension(ThemeResourceKey resourceKey)
        {
            ResourceKey = resourceKey;
        }

        public new ThemeResourceKey ResourceKey
        {
            get
            {
                Enum.TryParse(base.ResourceKey.ToString(), out ThemeResourceKey resourceKey);
                return resourceKey;
            }
            set => base.ResourceKey = value.ToString();
        }
    }
}
