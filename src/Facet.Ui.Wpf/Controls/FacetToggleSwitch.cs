using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Facet.Ui.Wpf.Controls
{
    public class FacetToggleSwitch : ToggleButton
    {
        static FacetToggleSwitch()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetToggleSwitch), new FrameworkPropertyMetadata(typeof(FacetToggleSwitch)));
        }

        public static readonly DependencyProperty OnContentProperty =
            DependencyProperty.Register(nameof(OnContent), typeof(object), typeof(FacetToggleSwitch), new PropertyMetadata("ON"));

        public object? OnContent
        {
            get => GetValue(OnContentProperty);
            set => SetValue(OnContentProperty, value);
        }

        public static readonly DependencyProperty OffContentProperty =
            DependencyProperty.Register(nameof(OffContent), typeof(object), typeof(FacetToggleSwitch), new PropertyMetadata("OFF"));

        public object? OffContent
        {
            get => GetValue(OffContentProperty);
            set => SetValue(OffContentProperty, value);
        }

        public static readonly DependencyProperty AccentBrushProperty =
            DependencyProperty.Register(nameof(AccentBrush), typeof(Brush), typeof(FacetToggleSwitch), new PropertyMetadata(null));

        public Brush? AccentBrush
        {
            get => (Brush?)GetValue(AccentBrushProperty);
            set => SetValue(AccentBrushProperty, value);
        }
    }
}
