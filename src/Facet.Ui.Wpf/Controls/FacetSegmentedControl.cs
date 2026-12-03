using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Facet.Ui.Wpf.Controls
{
    public class FacetSegmentedItem : RadioButton
    {
        static FacetSegmentedItem()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetSegmentedItem), new FrameworkPropertyMetadata(typeof(FacetSegmentedItem)));
        }

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(FacetSegmentedItem), new PropertyMetadata(null));

        public Geometry Icon
        {
            get => (Geometry)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(FacetSegmentedItem),
                new FrameworkPropertyMetadata(new CornerRadius(2), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty BadgeTextProperty =
            DependencyProperty.Register(nameof(BadgeText), typeof(string), typeof(FacetSegmentedItem), new PropertyMetadata(null));

        public string BadgeText
        {
            get => (string)GetValue(BadgeTextProperty);
            set => SetValue(BadgeTextProperty, value);
        }
    }

    public class FacetSegmentedControl : ListBox
    {
        static FacetSegmentedControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetSegmentedControl), new FrameworkPropertyMetadata(typeof(FacetSegmentedControl)));
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(FacetSegmentedControl),
                new FrameworkPropertyMetadata(new CornerRadius(2), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        protected override bool IsItemItsOwnContainerOverride(object item)
        {
            return item is FacetSegmentedItem;
        }

        protected override DependencyObject GetContainerForItemOverride()
        {
            return new FacetSegmentedItem();
        }
    }
}
