using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Facet.Ui.Wpf.Controls
{
    public enum FacetBadgeVariant
    {
        Primary,
        Secondary,
        Success,
        Warning,
        Danger,
        Info,
        Muted,
        Outline
    }

    public class FacetBadge : ContentControl
    {
        static FacetBadge()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetBadge), new FrameworkPropertyMetadata(typeof(FacetBadge)));
        }

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(nameof(Variant), typeof(FacetBadgeVariant), typeof(FacetBadge), new PropertyMetadata(FacetBadgeVariant.Primary));

        public FacetBadgeVariant Variant
        {
            get => (FacetBadgeVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(FacetBadge),
                new FrameworkPropertyMetadata(new CornerRadius(2), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }
    }
}
