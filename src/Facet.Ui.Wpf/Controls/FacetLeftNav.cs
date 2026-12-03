using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Facet.Ui.Wpf.Controls
{
    public class FacetNavItem : HeaderedItemsControl
    {
        static FacetNavItem()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetNavItem), new FrameworkPropertyMetadata(typeof(FacetNavItem)));
        }

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(FacetNavItem), new PropertyMetadata(null));

        public Geometry? Icon
        {
            get => (Geometry?)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public static readonly DependencyProperty BadgeProperty =
            DependencyProperty.Register(nameof(Badge), typeof(object), typeof(FacetNavItem), new PropertyMetadata(null));

        public object? Badge
        {
            get => GetValue(BadgeProperty);
            set => SetValue(BadgeProperty, value);
        }

        public static readonly DependencyProperty BadgeVariantProperty =
            DependencyProperty.Register(nameof(BadgeVariant), typeof(FacetBadgeVariant), typeof(FacetNavItem), new PropertyMetadata(FacetBadgeVariant.Primary));

        public FacetBadgeVariant BadgeVariant
        {
            get => (FacetBadgeVariant)GetValue(BadgeVariantProperty);
            set => SetValue(BadgeVariantProperty, value);
        }

        public static readonly DependencyProperty IsSelectedProperty =
            DependencyProperty.Register(nameof(IsSelected), typeof(bool), typeof(FacetNavItem),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsSelectedChanged));

        public bool IsSelected
        {
            get => (bool)GetValue(IsSelectedProperty);
            set => SetValue(IsSelectedProperty, value);
        }

        private static void OnIsSelectedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetNavItem item && (bool)e.NewValue)
            {
                item.RaiseEvent(new RoutedEventArgs(SelectedEvent, item));
            }
        }

        public static readonly RoutedEvent SelectedEvent =
            EventManager.RegisterRoutedEvent(nameof(Selected), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(FacetNavItem));

        public event RoutedEventHandler Selected
        {
            add => AddHandler(SelectedEvent, value);
            remove => RemoveHandler(SelectedEvent, value);
        }

        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.Register(nameof(Command), typeof(ICommand), typeof(FacetNavItem), new PropertyMetadata(null));

        public ICommand? Command
        {
            get => (ICommand?)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        public static readonly DependencyProperty CommandParameterProperty =
            DependencyProperty.Register(nameof(CommandParameter), typeof(object), typeof(FacetNavItem), new PropertyMetadata(null));

        public object? CommandParameter
        {
            get => GetValue(CommandParameterProperty);
            set => SetValue(CommandParameterProperty, value);
        }

        public static readonly DependencyProperty IsExpandedProperty =
            DependencyProperty.Register(nameof(IsExpanded), typeof(bool), typeof(FacetNavItem), new PropertyMetadata(false));

        public bool IsExpanded
        {
            get => (bool)GetValue(IsExpandedProperty);
            set => SetValue(IsExpandedProperty, value);
        }

        public static readonly DependencyProperty IsCompactProperty =
            DependencyProperty.Register(nameof(IsCompact), typeof(bool), typeof(FacetNavItem), new PropertyMetadata(false));

        public bool IsCompact
        {
            get => (bool)GetValue(IsCompactProperty);
            set => SetValue(IsCompactProperty, value);
        }

        public static readonly DependencyProperty NavigationKeyProperty =
            DependencyProperty.Register(nameof(NavigationKey), typeof(string), typeof(FacetNavItem), new PropertyMetadata(null));

        public string? NavigationKey
        {
            get => (string?)GetValue(NavigationKeyProperty);
            set => SetValue(NavigationKeyProperty, value);
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (!e.Handled)
            {
                if (HasItems)
                {
                    IsExpanded = !IsExpanded;
                }
                IsSelected = true;
                if (Command != null && Command.CanExecute(CommandParameter))
                {
                    Command.Execute(CommandParameter);
                }
                e.Handled = true;
            }
        }
    }

    public class FacetNavSection : HeaderedContentControl
    {
        static FacetNavSection()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetNavSection), new FrameworkPropertyMetadata(typeof(FacetNavSection)));
        }

        public static readonly DependencyProperty IsCompactProperty =
            DependencyProperty.Register(nameof(IsCompact), typeof(bool), typeof(FacetNavSection), new PropertyMetadata(false));

        public bool IsCompact
        {
            get => (bool)GetValue(IsCompactProperty);
            set => SetValue(IsCompactProperty, value);
        }
    }

    public class FacetLeftNav : HeaderedItemsControl
    {
        static FacetLeftNav()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetLeftNav), new FrameworkPropertyMetadata(typeof(FacetLeftNav)));
        }

        public static readonly DependencyProperty FooterProperty =
            DependencyProperty.Register(nameof(Footer), typeof(object), typeof(FacetLeftNav), new PropertyMetadata(null));

        public object? Footer
        {
            get => GetValue(FooterProperty);
            set => SetValue(FooterProperty, value);
        }

        public static readonly DependencyProperty IsCompactProperty =
            DependencyProperty.Register(nameof(IsCompact), typeof(bool), typeof(FacetLeftNav),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public bool IsCompact
        {
            get => (bool)GetValue(IsCompactProperty);
            set => SetValue(IsCompactProperty, value);
        }

        public static readonly DependencyProperty CompactWidthProperty =
            DependencyProperty.Register(nameof(CompactWidth), typeof(double), typeof(FacetLeftNav), new PropertyMetadata(48.0));

        public double CompactWidth
        {
            get => (double)GetValue(CompactWidthProperty);
            set => SetValue(CompactWidthProperty, value);
        }

        public static readonly DependencyProperty ExpandedWidthProperty =
            DependencyProperty.Register(nameof(ExpandedWidth), typeof(double), typeof(FacetLeftNav), new PropertyMetadata(220.0));

        public double ExpandedWidth
        {
            get => (double)GetValue(ExpandedWidthProperty);
            set => SetValue(ExpandedWidthProperty, value);
        }

        public static readonly DependencyProperty SelectedItemProperty =
            DependencyProperty.Register(nameof(SelectedItem), typeof(object), typeof(FacetLeftNav),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedItemChanged));

        public object? SelectedItem
        {
            get => GetValue(SelectedItemProperty);
            set => SetValue(SelectedItemProperty, value);
        }

        private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetLeftNav nav)
            {
                nav.UpdateSelection(e.NewValue);
                nav.RaiseEvent(new RoutedPropertyChangedEventArgs<object?>(e.OldValue, e.NewValue, SelectedItemChangedEvent));
            }
        }

        public static readonly RoutedEvent SelectedItemChangedEvent =
            EventManager.RegisterRoutedEvent(nameof(SelectedItemChanged), RoutingStrategy.Bubble,
                typeof(RoutedPropertyChangedEventHandler<object?>), typeof(FacetLeftNav));

        public event RoutedPropertyChangedEventHandler<object?> SelectedItemChanged
        {
            add => AddHandler(SelectedItemChangedEvent, value);
            remove => RemoveHandler(SelectedItemChangedEvent, value);
        }

        public FacetLeftNav()
        {
            AddHandler(FacetNavItem.SelectedEvent, new RoutedEventHandler(OnChildItemSelected));
        }

        private void OnChildItemSelected(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is FacetNavItem item)
            {
                SelectedItem = item;
                UpdateSelection(item);
            }
        }

        private void UpdateSelection(object? selected)
        {
            UnselectAllItems(this, selected);
        }

        private static void UnselectAllItems(ItemsControl parent, object? selected)
        {
            foreach (var item in parent.Items)
            {
                if (item is FacetNavItem navItem)
                {
                    if (navItem != selected && navItem.DataContext != selected)
                    {
                        navItem.IsSelected = false;
                    }
                    else
                    {
                        navItem.IsSelected = true;
                    }
                    UnselectAllItems(navItem, selected);
                }
                else
                {
                    var container = parent.ItemContainerGenerator.ContainerFromItem(item) as FacetNavItem;
                    if (container != null)
                    {
                        container.IsSelected = (item == selected);
                        UnselectAllItems(container, selected);
                    }
                }
            }
        }
    }
}
