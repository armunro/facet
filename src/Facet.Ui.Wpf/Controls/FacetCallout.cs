using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Facet.Ui.Wpf.Controls
{
    public enum FacetCalloutSeverity
    {
        Info,
        Success,
        Warning,
        Error
    }

    public class FacetCallout : ContentControl
    {
        static FacetCallout()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FacetCallout), new FrameworkPropertyMetadata(typeof(FacetCallout)));
        }

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(FacetCallout), new PropertyMetadata(string.Empty));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public static readonly DependencyProperty SeverityProperty =
            DependencyProperty.Register(nameof(Severity), typeof(FacetCalloutSeverity), typeof(FacetCallout), new PropertyMetadata(FacetCalloutSeverity.Info));

        public FacetCalloutSeverity Severity
        {
            get => (FacetCalloutSeverity)GetValue(SeverityProperty);
            set => SetValue(SeverityProperty, value);
        }

        public static readonly DependencyProperty IsDismissibleProperty =
            DependencyProperty.Register(nameof(IsDismissible), typeof(bool), typeof(FacetCallout), new PropertyMetadata(false));

        public bool IsDismissible
        {
            get => (bool)GetValue(IsDismissibleProperty);
            set => SetValue(IsDismissibleProperty, value);
        }

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(FacetCallout), new PropertyMetadata(null));

        public Geometry Icon
        {
            get => (Geometry)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(FacetCallout),
                new FrameworkPropertyMetadata(new CornerRadius(2), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty DismissCommandProperty =
            DependencyProperty.Register(nameof(DismissCommand), typeof(ICommand), typeof(FacetCallout), new PropertyMetadata(null));

        public ICommand DismissCommand
        {
            get => (ICommand)GetValue(DismissCommandProperty);
            set => SetValue(DismissCommandProperty, value);
        }

        public static readonly DependencyProperty ActionButtonContentProperty =
            DependencyProperty.Register(nameof(ActionButtonContent), typeof(object), typeof(FacetCallout), new PropertyMetadata(null));

        public object ActionButtonContent
        {
            get => GetValue(ActionButtonContentProperty);
            set => SetValue(ActionButtonContentProperty, value);
        }

        public static readonly DependencyProperty ActionCommandProperty =
            DependencyProperty.Register(nameof(ActionCommand), typeof(ICommand), typeof(FacetCallout), new PropertyMetadata(null));

        public ICommand ActionCommand
        {
            get => (ICommand)GetValue(ActionCommandProperty);
            set => SetValue(ActionCommandProperty, value);
        }

        public static readonly RoutedEvent DismissedEvent =
            EventManager.RegisterRoutedEvent(nameof(Dismissed), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(FacetCallout));

        public event RoutedEventHandler Dismissed
        {
            add => AddHandler(DismissedEvent, value);
            remove => RemoveHandler(DismissedEvent, value);
        }

        public void Dismiss()
        {
            Visibility = Visibility.Collapsed;

            if (DismissCommand?.CanExecute(this) == true)
            {
                DismissCommand.Execute(this);
            }

            RaiseEvent(new RoutedEventArgs(DismissedEvent, this));
        }
    }
}
