using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Facet.Ui.Wpf.Controls
{
    public class FacetIcon : Control
    {
        static FacetIcon()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetIcon), new FrameworkPropertyMetadata(typeof(FacetIcon)));
        }

        public static readonly DependencyProperty DataProperty =
            DependencyProperty.Register(nameof(Data), typeof(Geometry), typeof(FacetIcon), new PropertyMetadata(null));

        public Geometry? Data
        {
            get => (Geometry?)GetValue(DataProperty);
            set => SetValue(DataProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(nameof(Size), typeof(double), typeof(FacetIcon), new PropertyMetadata(14.0));

        public double Size
        {
            get => (double)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty FillProperty =
            DependencyProperty.Register(nameof(Fill), typeof(Brush), typeof(FacetIcon), new PropertyMetadata(null));

        public Brush? Fill
        {
            get => (Brush?)GetValue(FillProperty);
            set => SetValue(FillProperty, value);
        }
    }
}
