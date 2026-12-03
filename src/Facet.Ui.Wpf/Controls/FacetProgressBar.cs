using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Facet.Ui.Wpf.Controls
{
    public enum FacetProgressStyle
    {
        Slim,
        BarGraph
    }

    public class FacetProgressBar : ProgressBar
    {
        static FacetProgressBar()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetProgressBar), new FrameworkPropertyMetadata(typeof(FacetProgressBar)));
        }

        public static readonly DependencyProperty ProgressStyleProperty =
            DependencyProperty.Register(nameof(ProgressStyle), typeof(FacetProgressStyle), typeof(FacetProgressBar),
                new PropertyMetadata(FacetProgressStyle.Slim));

        public FacetProgressStyle ProgressStyle
        {
            get => (FacetProgressStyle)GetValue(ProgressStyleProperty);
            set => SetValue(ProgressStyleProperty, value);
        }

        public static readonly DependencyProperty SegmentCountProperty =
            DependencyProperty.Register(nameof(SegmentCount), typeof(int), typeof(FacetProgressBar),
                new PropertyMetadata(10));

        public int SegmentCount
        {
            get => (int)GetValue(SegmentCountProperty);
            set => SetValue(SegmentCountProperty, value);
        }

        public static readonly DependencyProperty SegmentSpacingProperty =
            DependencyProperty.Register(nameof(SegmentSpacing), typeof(double), typeof(FacetProgressBar),
                new PropertyMetadata(2.0));

        public double SegmentSpacing
        {
            get => (double)GetValue(SegmentSpacingProperty);
            set => SetValue(SegmentSpacingProperty, value);
        }
    }
}
