using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Facet.Ui.Wpf.Controls
{
    public enum FacetButtonGroupSize
    {
        Small,
        Default,
        Large
    }

    public enum FacetButtonGroupPosition
    {
        None,
        Single,
        First,
        Middle,
        Last
    }

    public class FacetButtonGroup : ItemsControl
    {
        static FacetButtonGroup()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetButtonGroup), new FrameworkPropertyMetadata(typeof(FacetButtonGroup)));
        }

        #region Dependency Properties

        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(
                nameof(Orientation),
                typeof(Orientation),
                typeof(FacetButtonGroup),
                new FrameworkPropertyMetadata(Orientation.Horizontal, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(FacetButtonGroup),
                new FrameworkPropertyMetadata(
                    new CornerRadius(2),
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static CornerRadius GetCornerRadius(DependencyObject obj)
        {
            ArgumentNullException.ThrowIfNull(obj);
            return (CornerRadius)obj.GetValue(CornerRadiusProperty);
        }

        public static void SetCornerRadius(DependencyObject obj, CornerRadius value)
        {
            ArgumentNullException.ThrowIfNull(obj);
            obj.SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                nameof(Size),
                typeof(FacetButtonGroupSize),
                typeof(FacetButtonGroup),
                new FrameworkPropertyMetadata(
                    FacetButtonGroupSize.Default,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.Inherits));

        public FacetButtonGroupSize Size
        {
            get => (FacetButtonGroupSize)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public static FacetButtonGroupSize GetSize(DependencyObject obj)
        {
            ArgumentNullException.ThrowIfNull(obj);
            return (FacetButtonGroupSize)obj.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject obj, FacetButtonGroupSize value)
        {
            ArgumentNullException.ThrowIfNull(obj);
            obj.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty PositionProperty =
            DependencyProperty.RegisterAttached(
                "Position",
                typeof(FacetButtonGroupPosition),
                typeof(FacetButtonGroup),
                new FrameworkPropertyMetadata(FacetButtonGroupPosition.None, FrameworkPropertyMetadataOptions.AffectsRender));

        public static FacetButtonGroupPosition GetPosition(DependencyObject obj)
        {
            ArgumentNullException.ThrowIfNull(obj);
            return (FacetButtonGroupPosition)obj.GetValue(PositionProperty);
        }

        public static void SetPosition(DependencyObject obj, FacetButtonGroupPosition value)
        {
            ArgumentNullException.ThrowIfNull(obj);
            obj.SetValue(PositionProperty, value);
        }

        #endregion

        protected override bool IsItemItsOwnContainerOverride(object item)
        {
            return item is UIElement;
        }

        protected override DependencyObject GetContainerForItemOverride()
        {
            return new Button();
        }
    }

    public class FacetButtonGroupPanel : StackPanel
    {
        private readonly HashSet<FrameworkElement> _subscribedChildren = new();

        public FacetButtonGroupPanel()
        {
            Loaded += (s, e) => UpdateChildren();
        }

        protected override Size MeasureOverride(Size constraint)
        {
            UpdateChildren();
            return base.MeasureOverride(constraint);
        }

        protected override Size ArrangeOverride(Size arrangeSize)
        {
            UpdateChildren();
            return base.ArrangeOverride(arrangeSize);
        }

        protected override void OnVisualChildrenChanged(DependencyObject visualAdded, DependencyObject visualRemoved)
        {
            base.OnVisualChildrenChanged(visualAdded, visualRemoved);

            if (visualRemoved is FrameworkElement removedFe && _subscribedChildren.Contains(removedFe))
            {
                UnsubscribeChildEvents(removedFe);
                _subscribedChildren.Remove(removedFe);
            }

            UpdateChildren();
        }

        private void UpdateChildren()
        {
            var parentGroup = FindParentButtonGroup();
            var orientation = parentGroup?.Orientation ?? Orientation;
            var groupRadius = parentGroup?.CornerRadius ?? FacetButtonGroup.GetCornerRadius(this);
            var groupSize = parentGroup?.Size ?? FacetButtonGroup.GetSize(this);

            var visibleElements = new List<FrameworkElement>();
            for (int i = 0; i < InternalChildren.Count; i++)
            {
                if (InternalChildren[i] is FrameworkElement fe && fe.Visibility != Visibility.Collapsed)
                {
                    visibleElements.Add(fe);
                    if (!_subscribedChildren.Contains(fe))
                    {
                        SubscribeChildEvents(fe);
                        _subscribedChildren.Add(fe);
                    }
                }
            }

            int count = visibleElements.Count;
            for (int i = 0; i < count; i++)
            {
                var fe = visibleElements[i];

                // 1. Position & CornerRadius
                FacetButtonGroupPosition pos;
                CornerRadius itemRadius;

                if (count == 1)
                {
                    pos = FacetButtonGroupPosition.Single;
                    itemRadius = groupRadius;
                }
                else if (i == 0)
                {
                    pos = FacetButtonGroupPosition.First;
                    itemRadius = orientation == Orientation.Horizontal
                        ? new CornerRadius(groupRadius.TopLeft, 0, 0, groupRadius.BottomLeft)
                        : new CornerRadius(groupRadius.TopLeft, groupRadius.TopRight, 0, 0);
                }
                else if (i == count - 1)
                {
                    pos = FacetButtonGroupPosition.Last;
                    itemRadius = orientation == Orientation.Horizontal
                        ? new CornerRadius(0, groupRadius.TopRight, groupRadius.BottomRight, 0)
                        : new CornerRadius(0, 0, groupRadius.BottomRight, groupRadius.BottomLeft);
                }
                else
                {
                    pos = FacetButtonGroupPosition.Middle;
                    itemRadius = new CornerRadius(0);
                }

                if (FacetButtonGroup.GetPosition(fe) != pos)
                {
                    FacetButtonGroup.SetPosition(fe, pos);
                }

                if (FacetButtonGroup.GetCornerRadius(fe) != itemRadius)
                {
                    FacetButtonGroup.SetCornerRadius(fe, itemRadius);
                }

                // 2. Margin for border collapsing
                Thickness expectedMargin = (i == 0)
                    ? new Thickness(0)
                    : (orientation == Orientation.Horizontal ? new Thickness(-1, 0, 0, 0) : new Thickness(0, -1, 0, 0));

                if (fe.Margin != expectedMargin)
                {
                    fe.Margin = expectedMargin;
                }

                // 3. Sizing
                ApplySize(fe, groupSize);
            }
        }

        private static void ApplySize(FrameworkElement fe, FacetButtonGroupSize size)
        {
            bool isTextInput = fe is TextBoxBase || fe is PasswordBox;

            if (size == FacetButtonGroupSize.Small)
            {
                if (double.IsNaN(fe.Height) || fe.Height == 28.0 || fe.Height == 36.0)
                {
                    fe.Height = 24.0;
                }
                if (fe is Control ctrl && (ctrl.ReadLocalValue(Control.PaddingProperty) == DependencyProperty.UnsetValue ||
                                           ctrl.Padding == new Thickness(8, 3, 8, 3) ||
                                           ctrl.Padding == new Thickness(6, 3, 6, 3) ||
                                           ctrl.Padding == new Thickness(4, 3, 4, 3) ||
                                           ctrl.Padding == new Thickness(12, 4, 12, 4) ||
                                           ctrl.Padding == new Thickness(8, 5, 8, 5)))
                {
                    ctrl.Padding = isTextInput ? new Thickness(5, 1, 5, 1) : new Thickness(6, 2, 6, 2);
                }
            }
            else if (size == FacetButtonGroupSize.Large)
            {
                if (double.IsNaN(fe.Height) || fe.Height == 28.0 || fe.Height == 24.0)
                {
                    fe.Height = 36.0;
                }
                if (fe is Control ctrl && (ctrl.ReadLocalValue(Control.PaddingProperty) == DependencyProperty.UnsetValue ||
                                           ctrl.Padding == new Thickness(8, 3, 8, 3) ||
                                           ctrl.Padding == new Thickness(6, 3, 6, 3) ||
                                           ctrl.Padding == new Thickness(4, 3, 4, 3) ||
                                           ctrl.Padding == new Thickness(6, 2, 6, 2) ||
                                           ctrl.Padding == new Thickness(5, 1, 5, 1)))
                {
                    ctrl.Padding = isTextInput ? new Thickness(8, 5, 8, 5) : new Thickness(12, 4, 12, 4);
                }
            }
            else
            {
                if (fe.Height == 24.0 || fe.Height == 36.0)
                {
                    fe.Height = 28.0;
                }
                if (fe is Control ctrl && (ctrl.Padding == new Thickness(6, 2, 6, 2) ||
                                           ctrl.Padding == new Thickness(5, 1, 5, 1) ||
                                           ctrl.Padding == new Thickness(12, 4, 12, 4) ||
                                           ctrl.Padding == new Thickness(8, 5, 8, 5)))
                {
                    ctrl.Padding = isTextInput ? new Thickness(6, 3, 6, 3) : new Thickness(8, 3, 8, 3);
                }
            }
        }

        private FacetButtonGroup? FindParentButtonGroup()
        {
            DependencyObject? current = this;
            while (current != null)
            {
                if (current is FacetButtonGroup bg)
                    return bg;
                current = VisualTreeHelper.GetParent(current) ?? LogicalTreeHelper.GetParent(current);
            }
            return null;
        }

        private void SubscribeChildEvents(FrameworkElement fe)
        {
            fe.MouseEnter += OnChildStateChanged;
            fe.MouseLeave += OnChildStateChanged;
            fe.GotKeyboardFocus += OnChildStateChanged;
            fe.LostKeyboardFocus += OnChildStateChanged;
            fe.GotFocus += OnChildStateChanged;
            fe.LostFocus += OnChildStateChanged;
            fe.IsKeyboardFocusWithinChanged += OnChildFocusWithinChanged;
            if (fe is ToggleButton tb)
            {
                tb.Checked += OnChildStateChanged;
                tb.Unchecked += OnChildStateChanged;
            }
        }

        private void UnsubscribeChildEvents(FrameworkElement fe)
        {
            fe.MouseEnter -= OnChildStateChanged;
            fe.MouseLeave -= OnChildStateChanged;
            fe.GotKeyboardFocus -= OnChildStateChanged;
            fe.LostKeyboardFocus -= OnChildStateChanged;
            fe.GotFocus -= OnChildStateChanged;
            fe.LostFocus -= OnChildStateChanged;
            fe.IsKeyboardFocusWithinChanged -= OnChildFocusWithinChanged;
            if (fe is ToggleButton tb)
            {
                tb.Checked -= OnChildStateChanged;
                tb.Unchecked -= OnChildStateChanged;
            }
        }

        private void OnChildFocusWithinChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is FrameworkElement fe)
            {
                UpdateChildZIndex(fe);
            }
        }

        private void OnChildStateChanged(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement fe)
            {
                UpdateChildZIndex(fe);
            }
        }

        private void UpdateChildZIndex(FrameworkElement fe)
        {
            bool isElevated = fe.IsMouseOver || fe.IsKeyboardFocusWithin || fe.IsFocused || (fe is ToggleButton tb && tb.IsChecked == true);
            SetZIndex(fe, isElevated ? 2 : 0);
        }
    }
}
