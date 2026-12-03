using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Facet.Ui.Wpf.Controls
{
    public enum SparklineType
    {
        Line = 0,
        Area = 1,
        Bar = 2
    }

    public class FacetSparkline : FrameworkElement
    {
        static FacetSparkline()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(FacetSparkline),
                new FrameworkPropertyMetadata(typeof(FacetSparkline)));
        }

        #region Dependency Properties

        public static readonly DependencyProperty ValuesProperty =
            DependencyProperty.Register(
                nameof(Values),
                typeof(IEnumerable<double>),
                typeof(FacetSparkline),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnValuesChanged));

        public IEnumerable<double>? Values
        {
            get => (IEnumerable<double>?)GetValue(ValuesProperty);
            set => SetValue(ValuesProperty, value);
        }

        public static readonly DependencyProperty TypeProperty =
            DependencyProperty.Register(
                nameof(Type),
                typeof(SparklineType),
                typeof(FacetSparkline),
                new FrameworkPropertyMetadata(SparklineType.Line, FrameworkPropertyMetadataOptions.AffectsRender));

        public SparklineType Type
        {
            get => (SparklineType)GetValue(TypeProperty);
            set => SetValue(TypeProperty, value);
        }

        public static readonly DependencyProperty StrokeProperty =
            DependencyProperty.Register(
                nameof(Stroke),
                typeof(Brush),
                typeof(FacetSparkline),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public Brush? Stroke
        {
            get => (Brush?)GetValue(StrokeProperty);
            set => SetValue(StrokeProperty, value);
        }

        public static readonly DependencyProperty FillProperty =
            DependencyProperty.Register(
                nameof(Fill),
                typeof(Brush),
                typeof(FacetSparkline),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public Brush? Fill
        {
            get => (Brush?)GetValue(FillProperty);
            set => SetValue(FillProperty, value);
        }

        public static readonly DependencyProperty StrokeThicknessProperty =
            DependencyProperty.Register(
                nameof(StrokeThickness),
                typeof(double),
                typeof(FacetSparkline),
                new FrameworkPropertyMetadata(1.5, FrameworkPropertyMetadataOptions.AffectsRender));

        public double StrokeThickness
        {
            get => (double)GetValue(StrokeThicknessProperty);
            set => SetValue(StrokeThicknessProperty, value);
        }

        public static readonly DependencyProperty MinValueProperty =
            DependencyProperty.Register(
                nameof(MinValue),
                typeof(double?),
                typeof(FacetSparkline),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public double? MinValue
        {
            get => (double?)GetValue(MinValueProperty);
            set => SetValue(MinValueProperty, value);
        }

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register(
                nameof(MaxValue),
                typeof(double?),
                typeof(FacetSparkline),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public double? MaxValue
        {
            get => (double?)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        public static readonly DependencyProperty ShowDotsProperty =
            DependencyProperty.Register(
                nameof(ShowDots),
                typeof(bool),
                typeof(FacetSparkline),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

        public bool ShowDots
        {
            get => (bool)GetValue(ShowDotsProperty);
            set => SetValue(ShowDotsProperty, value);
        }

        public static readonly DependencyProperty HighlightLastPointProperty =
            DependencyProperty.Register(
                nameof(HighlightLastPoint),
                typeof(bool),
                typeof(FacetSparkline),
                new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        public bool HighlightLastPoint
        {
            get => (bool)GetValue(HighlightLastPointProperty);
            set => SetValue(HighlightLastPointProperty, value);
        }

        public static readonly DependencyProperty LastPointBrushProperty =
            DependencyProperty.Register(
                nameof(LastPointBrush),
                typeof(Brush),
                typeof(FacetSparkline),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public Brush? LastPointBrush
        {
            get => (Brush?)GetValue(LastPointBrushProperty);
            set => SetValue(LastPointBrushProperty, value);
        }

        public static readonly DependencyProperty PointRadiusProperty =
            DependencyProperty.Register(
                nameof(PointRadius),
                typeof(double),
                typeof(FacetSparkline),
                new FrameworkPropertyMetadata(2.5, FrameworkPropertyMetadataOptions.AffectsRender));

        public double PointRadius
        {
            get => (double)GetValue(PointRadiusProperty);
            set => SetValue(PointRadiusProperty, value);
        }

        #endregion

        private static void OnValuesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetSparkline sparkline)
            {
                if (e.OldValue is INotifyCollectionChanged oldNcc)
                {
                    oldNcc.CollectionChanged -= sparkline.OnValuesCollectionChanged;
                }
                if (e.NewValue is INotifyCollectionChanged newNcc)
                {
                    newNcc.CollectionChanged += sparkline.OnValuesCollectionChanged;
                }
            }
        }

        private void OnValuesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            var values = Values?.ToList();
            if (values == null || values.Count == 0 || ActualWidth <= 0 || ActualHeight <= 0)
            {
                return;
            }

            double width = ActualWidth;
            double height = ActualHeight;

            Brush strokeBrush = Stroke ?? (TryFindResource("Facet.Wpf.Ui.Brush.Primary") as Brush ?? Brushes.DeepSkyBlue);
            Brush fillBrush = Fill ?? (TryFindResource("Facet.Wpf.Ui.Brush.Primary.Muted") as Brush ?? new SolidColorBrush(Color.FromArgb(40, 14, 165, 233)));
            Brush lastDotBrush = LastPointBrush ?? strokeBrush;

            double min = MinValue ?? values.Min();
            double max = MaxValue ?? values.Max();
            double range = max - min;
            if (range <= double.Epsilon)
            {
                range = 1.0;
            }

            double paddingX = (Type == SparklineType.Bar) ? 1.0 : Math.Max(PointRadius, StrokeThickness);
            double paddingY = Math.Max(PointRadius + 1.0, StrokeThickness);
            double usableWidth = Math.Max(1.0, width - (2 * paddingX));
            double usableHeight = Math.Max(1.0, height - (2 * paddingY));

            if (Type == SparklineType.Bar)
            {
                RenderBars(dc, values, min, max, range, paddingX, paddingY, usableWidth, usableHeight, strokeBrush, fillBrush);
            }
            else
            {
                RenderLineOrArea(dc, values, min, max, range, paddingX, paddingY, usableWidth, usableHeight, strokeBrush, fillBrush, lastDotBrush);
            }
        }

        private void RenderLineOrArea(
            DrawingContext dc,
            List<double> values,
            double min,
            double max,
            double range,
            double paddingX,
            double paddingY,
            double usableWidth,
            double usableHeight,
            Brush strokeBrush,
            Brush fillBrush,
            Brush lastDotBrush)
        {
            int count = values.Count;
            var points = new Point[count];
            double step = count > 1 ? usableWidth / (count - 1) : 0;

            for (int i = 0; i < count; i++)
            {
                double x = paddingX + (i * step);
                double norm = (values[i] - min) / range;
                double y = paddingY + usableHeight - (norm * usableHeight);
                points[i] = new Point(x, y);
            }

            var pen = new Pen(strokeBrush, StrokeThickness)
            {
                StartLineCap = PenLineCap.Round,
                EndLineCap = PenLineCap.Round,
                LineJoin = PenLineJoin.Round
            };
            pen.Freeze();

            if (Type == SparklineType.Area && count > 1)
            {
                var areaGeometry = new StreamGeometry();
                using (var ctx = areaGeometry.Open())
                {
                    ctx.BeginFigure(new Point(points[0].X, paddingY + usableHeight), true, true);
                    ctx.LineTo(points[0], true, false);
                    for (int i = 1; i < count; i++)
                    {
                        ctx.LineTo(points[i], true, false);
                    }
                    ctx.LineTo(new Point(points[^1].X, paddingY + usableHeight), true, false);
                }
                areaGeometry.Freeze();
                dc.DrawGeometry(fillBrush, null, areaGeometry);
            }

            if (count > 1)
            {
                var lineGeometry = new StreamGeometry();
                using (var ctx = lineGeometry.Open())
                {
                    ctx.BeginFigure(points[0], false, false);
                    for (int i = 1; i < count; i++)
                    {
                        ctx.LineTo(points[i], true, false);
                    }
                }
                lineGeometry.Freeze();
                dc.DrawGeometry(null, pen, lineGeometry);
            }

            // Draw points/dots
            if (ShowDots && count > 1)
            {
                for (int i = 0; i < count; i++)
                {
                    dc.DrawEllipse(strokeBrush, null, points[i], PointRadius, PointRadius);
                }
            }

            if (HighlightLastPoint && count > 0)
            {
                var last = points[^1];
                dc.DrawEllipse(lastDotBrush, null, last, PointRadius + 0.5, PointRadius + 0.5);
            }
        }

        private void RenderBars(
            DrawingContext dc,
            List<double> values,
            double min,
            double max,
            double range,
            double paddingX,
            double paddingY,
            double usableWidth,
            double usableHeight,
            Brush strokeBrush,
            Brush fillBrush)
        {
            int count = values.Count;
            if (count == 0) return;

            double slotWidth = usableWidth / count;
            double barWidth = Math.Max(1.0, slotWidth * 0.7);
            double gap = slotWidth - barWidth;

            Brush barBrush = Fill ?? strokeBrush;

            for (int i = 0; i < count; i++)
            {
                double norm = (values[i] - min) / range;
                double barHeight = Math.Max(1.0, norm * usableHeight);
                double x = paddingX + (i * slotWidth) + (gap / 2.0);
                double y = paddingY + usableHeight - barHeight;

                var rect = new Rect(x, y, barWidth, barHeight);
                dc.DrawRectangle(barBrush, null, rect);
            }
        }
    }
}
