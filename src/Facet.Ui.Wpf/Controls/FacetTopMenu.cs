using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Facet.Ui.Wpf.Controls
{
    public class FacetTopMenuItem : MenuItem
    {
        static FacetTopMenuItem()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetTopMenuItem), new FrameworkPropertyMetadata(typeof(FacetTopMenuItem)));
        }

        public static readonly DependencyProperty IconGeometryProperty =
            DependencyProperty.Register(nameof(IconGeometry), typeof(Geometry), typeof(FacetTopMenuItem), new PropertyMetadata(null));

        public Geometry? IconGeometry
        {
            get => (Geometry?)GetValue(IconGeometryProperty);
            set => SetValue(IconGeometryProperty, value);
        }

        public static readonly DependencyProperty BadgeProperty =
            DependencyProperty.Register(nameof(Badge), typeof(object), typeof(FacetTopMenuItem), new PropertyMetadata(null));

        public object? Badge
        {
            get => GetValue(BadgeProperty);
            set => SetValue(BadgeProperty, value);
        }

        public static readonly DependencyProperty IsActiveProperty =
            DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(FacetTopMenuItem), new PropertyMetadata(false));

        public bool IsActive
        {
            get => (bool)GetValue(IsActiveProperty);
            set => SetValue(IsActiveProperty, value);
        }
    }

    public class FacetTopMenu : Menu
    {
        static FacetTopMenu()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetTopMenu), new FrameworkPropertyMetadata(typeof(FacetTopMenu)));
        }

        public static readonly DependencyProperty BrandContentProperty =
            DependencyProperty.Register(nameof(BrandContent), typeof(object), typeof(FacetTopMenu), new PropertyMetadata(null));

        public object? BrandContent
        {
            get => GetValue(BrandContentProperty);
            set => SetValue(BrandContentProperty, value);
        }

        public static readonly DependencyProperty ActionsContentProperty =
            DependencyProperty.Register(nameof(ActionsContent), typeof(object), typeof(FacetTopMenu), new PropertyMetadata(null));

        public object? ActionsContent
        {
            get => GetValue(ActionsContentProperty);
            set => SetValue(ActionsContentProperty, value);
        }

        public static readonly DependencyProperty RightContentProperty =
            DependencyProperty.Register(nameof(RightContent), typeof(object), typeof(FacetTopMenu), new PropertyMetadata(null));

        public object? RightContent
        {
            get => GetValue(RightContentProperty);
            set => SetValue(RightContentProperty, value);
        }
    }
}
