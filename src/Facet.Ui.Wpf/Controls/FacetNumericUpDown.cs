using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Facet.Ui.Wpf.Controls
{
    [TemplatePart(Name = PartTextBox, Type = typeof(TextBox))]
    [TemplatePart(Name = PartUpButton, Type = typeof(ButtonBase))]
    [TemplatePart(Name = PartDownButton, Type = typeof(ButtonBase))]
    public class FacetNumericUpDown : Control
    {
        public const string PartTextBox = "PART_TextBox";
        public const string PartUpButton = "PART_UpButton";
        public const string PartDownButton = "PART_DownButton";

        private TextBox? _textBox;
        private ButtonBase? _upButton;
        private ButtonBase? _downButton;
        private bool _isInternalTextChange;

        static FacetNumericUpDown()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(FacetNumericUpDown),
                new FrameworkPropertyMetadata(typeof(FacetNumericUpDown)));
        }

        public FacetNumericUpDown()
        {
            UpCommand = new RelayCommand(_ => StepUp(), _ => CanStepUp());
            DownCommand = new RelayCommand(_ => StepDown(), _ => CanStepDown());
        }

        #region Dependency Properties

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                nameof(Value),
                typeof(double),
                typeof(FacetNumericUpDown),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged, CoerceValue));

        public double Value
        {
            get => (double)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public static readonly DependencyProperty MinimumProperty =
            DependencyProperty.Register(
                nameof(Minimum),
                typeof(double),
                typeof(FacetNumericUpDown),
                new FrameworkPropertyMetadata(double.MinValue, OnMinimumChanged));

        public double Minimum
        {
            get => (double)GetValue(MinimumProperty);
            set => SetValue(MinimumProperty, value);
        }

        public static readonly DependencyProperty MaximumProperty =
            DependencyProperty.Register(
                nameof(Maximum),
                typeof(double),
                typeof(FacetNumericUpDown),
                new FrameworkPropertyMetadata(double.MaxValue, OnMaximumChanged));

        public double Maximum
        {
            get => (double)GetValue(MaximumProperty);
            set => SetValue(MaximumProperty, value);
        }

        public static readonly DependencyProperty SmallChangeProperty =
            DependencyProperty.Register(
                nameof(SmallChange),
                typeof(double),
                typeof(FacetNumericUpDown),
                new FrameworkPropertyMetadata(1.0));

        public double SmallChange
        {
            get => (double)GetValue(SmallChangeProperty);
            set => SetValue(SmallChangeProperty, value);
        }

        public static readonly DependencyProperty DecimalPlacesProperty =
            DependencyProperty.Register(
                nameof(DecimalPlaces),
                typeof(int),
                typeof(FacetNumericUpDown),
                new FrameworkPropertyMetadata(0, OnDecimalPlacesChanged));

        public int DecimalPlaces
        {
            get => (int)GetValue(DecimalPlacesProperty);
            set => SetValue(DecimalPlacesProperty, value);
        }

        public static readonly DependencyProperty UnitProperty =
            DependencyProperty.Register(
                nameof(Unit),
                typeof(string),
                typeof(FacetNumericUpDown),
                new FrameworkPropertyMetadata(string.Empty));

        public string Unit
        {
            get => (string)GetValue(UnitProperty);
            set => SetValue(UnitProperty, value);
        }

        public static readonly DependencyProperty FormatProperty =
            DependencyProperty.Register(
                nameof(Format),
                typeof(string),
                typeof(FacetNumericUpDown),
                new FrameworkPropertyMetadata(null, OnFormatChanged));

        public string? Format
        {
            get => (string?)GetValue(FormatProperty);
            set => SetValue(FormatProperty, value);
        }

        public static readonly DependencyProperty IsReadOnlyProperty =
            DependencyProperty.Register(
                nameof(IsReadOnly),
                typeof(bool),
                typeof(FacetNumericUpDown),
                new FrameworkPropertyMetadata(false));

        public bool IsReadOnly
        {
            get => (bool)GetValue(IsReadOnlyProperty);
            set => SetValue(IsReadOnlyProperty, value);
        }

        public static readonly DependencyProperty UpCommandProperty =
            DependencyProperty.Register(
                nameof(UpCommand),
                typeof(ICommand),
                typeof(FacetNumericUpDown),
                new PropertyMetadata(null));

        public ICommand? UpCommand
        {
            get => (ICommand?)GetValue(UpCommandProperty);
            set => SetValue(UpCommandProperty, value);
        }

        public static readonly DependencyProperty DownCommandProperty =
            DependencyProperty.Register(
                nameof(DownCommand),
                typeof(ICommand),
                typeof(FacetNumericUpDown),
                new PropertyMetadata(null));

        public ICommand? DownCommand
        {
            get => (ICommand?)GetValue(DownCommandProperty);
            set => SetValue(DownCommandProperty, value);
        }

        public static readonly RoutedEvent ValueChangedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(ValueChanged),
                RoutingStrategy.Bubble,
                typeof(RoutedPropertyChangedEventHandler<double>),
                typeof(FacetNumericUpDown));

        public event RoutedPropertyChangedEventHandler<double> ValueChanged
        {
            add => AddHandler(ValueChangedEvent, value);
            remove => RemoveHandler(ValueChangedEvent, value);
        }

        #endregion

        #region Property Callbacks

        private static object CoerceValue(DependencyObject d, object baseValue)
        {
            if (d is FacetNumericUpDown control && baseValue is double val)
            {
                if (val < control.Minimum) return control.Minimum;
                if (val > control.Maximum) return control.Maximum;
                if (control.DecimalPlaces >= 0)
                {
                    return Math.Round(val, control.DecimalPlaces, MidpointRounding.AwayFromZero);
                }
            }
            return baseValue;
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetNumericUpDown control)
            {
                control.UpdateTextBoxText();
                var args = new RoutedPropertyChangedEventArgs<double>((double)e.OldValue, (double)e.NewValue, ValueChangedEvent);
                control.RaiseEvent(args);
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private static void OnMinimumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetNumericUpDown control)
            {
                control.CoerceValue(ValueProperty);
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private static void OnMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetNumericUpDown control)
            {
                control.CoerceValue(ValueProperty);
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private static void OnDecimalPlacesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetNumericUpDown control)
            {
                control.CoerceValue(ValueProperty);
                control.UpdateTextBoxText();
            }
        }

        private static void OnFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetNumericUpDown control)
            {
                control.UpdateTextBoxText();
            }
        }

        #endregion

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (_textBox != null)
            {
                _textBox.LostFocus -= OnTextBoxLostFocus;
                _textBox.KeyDown -= OnTextBoxKeyDown;
                _textBox.TextChanged -= OnTextBoxTextChanged;
            }

            _textBox = GetTemplateChild(PartTextBox) as TextBox;
            _upButton = GetTemplateChild(PartUpButton) as ButtonBase;
            _downButton = GetTemplateChild(PartDownButton) as ButtonBase;

            if (_textBox != null)
            {
                _textBox.LostFocus += OnTextBoxLostFocus;
                _textBox.KeyDown += OnTextBoxKeyDown;
                _textBox.TextChanged += OnTextBoxTextChanged;
                UpdateTextBoxText();
            }

            if (_upButton != null)
            {
                _upButton.Command = UpCommand;
            }

            if (_downButton != null)
            {
                _downButton.Command = DownCommand;
            }
        }

        private void OnTextBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isInternalTextChange || _textBox == null || IsReadOnly) return;
            // Validate and parse if valid
            if (double.TryParse(_textBox.Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out var parsed) ||
                double.TryParse(_textBox.Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out parsed))
            {
                var clamped = Math.Clamp(parsed, Minimum, Maximum);
                if (DecimalPlaces >= 0)
                {
                    clamped = Math.Round(clamped, DecimalPlaces, MidpointRounding.AwayFromZero);
                }
                if (Math.Abs(Value - clamped) > double.Epsilon)
                {
                    _isInternalTextChange = true;
                    try
                    {
                        Value = clamped;
                    }
                    finally
                    {
                        _isInternalTextChange = false;
                    }
                }
            }
        }

        private void OnTextBoxLostFocus(object sender, RoutedEventArgs e)
        {
            CommitText();
        }

        private void OnTextBoxKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                CommitText();
                e.Handled = true;
            }
            else if (e.Key == Key.Up)
            {
                StepUp();
                e.Handled = true;
            }
            else if (e.Key == Key.Down)
            {
                StepDown();
                e.Handled = true;
            }
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);
            if (!IsReadOnly && IsEnabled)
            {
                if (e.Delta > 0)
                {
                    StepUp();
                }
                else if (e.Delta < 0)
                {
                    StepDown();
                }
                e.Handled = true;
            }
        }

        public void StepUp()
        {
            if (IsReadOnly || !IsEnabled) return;
            var newVal = Value + SmallChange;
            Value = Math.Clamp(newVal, Minimum, Maximum);
        }

        public void StepDown()
        {
            if (IsReadOnly || !IsEnabled) return;
            var newVal = Value - SmallChange;
            Value = Math.Clamp(newVal, Minimum, Maximum);
        }

        public bool CanStepUp() => !IsReadOnly && IsEnabled && Value < Maximum;
        public bool CanStepDown() => !IsReadOnly && IsEnabled && Value > Minimum;

        private void CommitText()
        {
            if (_textBox == null) return;

            if (double.TryParse(_textBox.Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out var parsed) ||
                double.TryParse(_textBox.Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out parsed))
            {
                Value = Math.Clamp(parsed, Minimum, Maximum);
            }
            UpdateTextBoxText();
        }

        private void UpdateTextBoxText()
        {
            if (_textBox == null || _isInternalTextChange) return;

            _isInternalTextChange = true;
            try
            {
                string formatted;
                if (!string.IsNullOrEmpty(Format))
                {
                    formatted = Value.ToString(Format, CultureInfo.CurrentCulture);
                }
                else if (DecimalPlaces > 0)
                {
                    formatted = Value.ToString($"F{DecimalPlaces}", CultureInfo.CurrentCulture);
                }
                else
                {
                    formatted = Value.ToString("F0", CultureInfo.CurrentCulture);
                }

                _textBox.Text = formatted;
            }
            finally
            {
                _isInternalTextChange = false;
            }
        }
    }
}
