using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Facet.Ui.Wpf.Controls
{
    public enum FacetStatusType
    {
        Online,
        Offline,
        Busy,
        Away,
        Warning,
        Custom
    }

    public class FacetStatusIndicator : Control
    {
        static FacetStatusIndicator()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetStatusIndicator), new FrameworkPropertyMetadata(typeof(FacetStatusIndicator)));
        }

        public static readonly DependencyProperty StatusProperty =
            DependencyProperty.Register(nameof(Status), typeof(FacetStatusType), typeof(FacetStatusIndicator), new PropertyMetadata(FacetStatusType.Online));

        public FacetStatusType Status
        {
            get => (FacetStatusType)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(nameof(Size), typeof(double), typeof(FacetStatusIndicator), new PropertyMetadata(8.0));

        public double Size
        {
            get => (double)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty IsPulsingProperty =
            DependencyProperty.Register(nameof(IsPulsing), typeof(bool), typeof(FacetStatusIndicator), new PropertyMetadata(false));

        public bool IsPulsing
        {
            get => (bool)GetValue(IsPulsingProperty);
            set => SetValue(IsPulsingProperty, value);
        }

        public static readonly DependencyProperty CustomBrushProperty =
            DependencyProperty.Register(nameof(CustomBrush), typeof(Brush), typeof(FacetStatusIndicator), new PropertyMetadata(null));

        public Brush? CustomBrush
        {
            get => (Brush?)GetValue(CustomBrushProperty);
            set => SetValue(CustomBrushProperty, value);
        }
    }
}
