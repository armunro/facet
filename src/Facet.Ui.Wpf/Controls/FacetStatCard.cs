using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Facet.Ui.Wpf.Controls
{
    public enum FacetTrendDirection
    {
        None,
        Up,
        Down,
        Neutral
    }

    public class FacetStatCard : ContentControl
    {
        static FacetStatCard()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetStatCard), new FrameworkPropertyMetadata(typeof(FacetStatCard)));
        }

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(FacetStatCard), new PropertyMetadata(string.Empty));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(string), typeof(FacetStatCard), new PropertyMetadata(string.Empty));

        public string Value
        {
            get => (string)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public static readonly DependencyProperty UnitProperty =
            DependencyProperty.Register(nameof(Unit), typeof(string), typeof(FacetStatCard), new PropertyMetadata(string.Empty));

        public string Unit
        {
            get => (string)GetValue(UnitProperty);
            set => SetValue(UnitProperty, value);
        }

        public static readonly DependencyProperty TrendTextProperty =
            DependencyProperty.Register(nameof(TrendText), typeof(string), typeof(FacetStatCard), new PropertyMetadata(string.Empty));

        public string TrendText
        {
            get => (string)GetValue(TrendTextProperty);
            set => SetValue(TrendTextProperty, value);
        }

        public static readonly DependencyProperty TrendDirectionProperty =
            DependencyProperty.Register(nameof(TrendDirection), typeof(FacetTrendDirection), typeof(FacetStatCard), new PropertyMetadata(FacetTrendDirection.None));

        public FacetTrendDirection TrendDirection
        {
            get => (FacetTrendDirection)GetValue(TrendDirectionProperty);
            set => SetValue(TrendDirectionProperty, value);
        }

        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.Register(nameof(Description), typeof(string), typeof(FacetStatCard), new PropertyMetadata(string.Empty));

        public string Description
        {
            get => (string)GetValue(DescriptionProperty);
            set => SetValue(DescriptionProperty, value);
        }

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(FacetStatCard), new PropertyMetadata(null));

        public Geometry Icon
        {
            get => (Geometry)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public static readonly DependencyProperty AccentBrushProperty =
            DependencyProperty.Register(nameof(AccentBrush), typeof(Brush), typeof(FacetStatCard), new PropertyMetadata(null));

        public Brush AccentBrush
        {
            get => (Brush)GetValue(AccentBrushProperty);
            set => SetValue(AccentBrushProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(FacetStatCard),
                new FrameworkPropertyMetadata(new CornerRadius(2), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty ShowTopAccentProperty =
            DependencyProperty.Register(nameof(ShowTopAccent), typeof(bool), typeof(FacetStatCard), new PropertyMetadata(false));

        public bool ShowTopAccent
        {
            get => (bool)GetValue(ShowTopAccentProperty);
            set => SetValue(ShowTopAccentProperty, value);
        }
    }
}
