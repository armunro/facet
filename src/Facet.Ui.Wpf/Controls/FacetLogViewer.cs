using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace Facet.Ui.Wpf.Controls
{
    public enum FacetLogLevel
    {
        Trace = 0,
        Debug = 1,
        Info = 2,
        Warning = 3,
        Error = 4,
        Fatal = 5
    }

    public class FacetLogEntry : INotifyPropertyChanged
    {
        private DateTime _timestamp = DateTime.Now;
        private FacetLogLevel _level = FacetLogLevel.Info;
        private string _message = string.Empty;
        private string? _source;
        private string? _exception;
        private int _lineNumber;

        public DateTime Timestamp
        {
            get => _timestamp;
            set
            {
                if (_timestamp != value)
                {
                    _timestamp = value;
                    OnPropertyChanged(nameof(Timestamp));
                }
            }
        }

        public FacetLogLevel Level
        {
            get => _level;
            set
            {
                if (_level != value)
                {
                    _level = value;
                    OnPropertyChanged(nameof(Level));
                }
            }
        }

        public string Message
        {
            get => _message;
            set
            {
                if (_message != value)
                {
                    _message = value;
                    OnPropertyChanged(nameof(Message));
                }
            }
        }

        public string? Source
        {
            get => _source;
            set
            {
                if (_source != value)
                {
                    _source = value;
                    OnPropertyChanged(nameof(Source));
                }
            }
        }

        public string? Exception
        {
            get => _exception;
            set
            {
                if (_exception != value)
                {
                    _exception = value;
                    OnPropertyChanged(nameof(Exception));
                }
            }
        }

        public int LineNumber
        {
            get => _lineNumber;
            set
            {
                if (_lineNumber != value)
                {
                    _lineNumber = value;
                    OnPropertyChanged(nameof(LineNumber));
                }
            }
        }

        public FacetLogEntry() { }

        public FacetLogEntry(string message, FacetLogLevel level = FacetLogLevel.Info, string? source = null, string? exception = null)
        {
            Timestamp = DateTime.Now;
            Message = message;
            Level = level;
            Source = source;
            Exception = exception;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append($"[{Timestamp:HH:mm:ss.fff}] [{Level.ToString().ToUpperInvariant()}] ");
            if (!string.IsNullOrEmpty(Source))
            {
                sb.Append($"[{Source}] ");
            }
            sb.Append(Message);
            if (!string.IsNullOrEmpty(Exception))
            {
                sb.AppendLine();
                sb.Append(Exception);
            }
            return sb.ToString();
        }
    }

    [TemplatePart(Name = PartScrollViewer, Type = typeof(ScrollViewer))]
    [TemplatePart(Name = PartListView, Type = typeof(ListView))]
    public class FacetLogViewer : Control
    {
        public const string PartScrollViewer = "PART_ScrollViewer";
        public const string PartListView = "PART_ListView";

        private ScrollViewer? _scrollViewer;
        private ListView? _listView;
        private readonly ObservableCollection<FacetLogEntry> _internalEntries = new();
        private ICollectionView? _collectionView;

        static FacetLogViewer()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(FacetLogViewer),
                new FrameworkPropertyMetadata(typeof(FacetLogViewer)));
        }

        public FacetLogViewer()
        {
            Entries = _internalEntries;
            SetupCollectionView(Entries);

            ClearCommand = new RelayCommand(_ => Clear());
            CopyCommand = new RelayCommand(_ => CopyAllToClipboard());
        }

        #region Dependency Properties

        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register(
                nameof(ItemsSource),
                typeof(IEnumerable),
                typeof(FacetLogViewer),
                new PropertyMetadata(null, OnItemsSourceChanged));

        public IEnumerable? ItemsSource
        {
            get => (IEnumerable?)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }

        public static readonly DependencyProperty EntriesProperty =
            DependencyProperty.Register(
                nameof(Entries),
                typeof(IEnumerable<FacetLogEntry>),
                typeof(FacetLogViewer),
                new PropertyMetadata(null, OnEntriesChanged));

        public IEnumerable<FacetLogEntry> Entries
        {
            get => (IEnumerable<FacetLogEntry>)GetValue(EntriesProperty);
            set => SetValue(EntriesProperty, value);
        }

        public static readonly DependencyProperty FilterTextProperty =
            DependencyProperty.Register(
                nameof(FilterText),
                typeof(string),
                typeof(FacetLogViewer),
                new PropertyMetadata(string.Empty, OnFilterChanged));

        public string FilterText
        {
            get => (string)GetValue(FilterTextProperty);
            set => SetValue(FilterTextProperty, value);
        }

        public static readonly DependencyProperty MinLevelProperty =
            DependencyProperty.Register(
                nameof(MinLevel),
                typeof(FacetLogLevel),
                typeof(FacetLogViewer),
                new PropertyMetadata(FacetLogLevel.Trace, OnFilterChanged));

        public FacetLogLevel MinLevel
        {
            get => (FacetLogLevel)GetValue(MinLevelProperty);
            set => SetValue(MinLevelProperty, value);
        }

        public static readonly DependencyProperty AutoScrollProperty =
            DependencyProperty.Register(
                nameof(AutoScroll),
                typeof(bool),
                typeof(FacetLogViewer),
                new PropertyMetadata(true));

        public bool AutoScroll
        {
            get => (bool)GetValue(AutoScrollProperty);
            set => SetValue(AutoScrollProperty, value);
        }

        public static readonly DependencyProperty ShowTimestampProperty =
            DependencyProperty.Register(
                nameof(ShowTimestamp),
                typeof(bool),
                typeof(FacetLogViewer),
                new PropertyMetadata(true));

        public bool ShowTimestamp
        {
            get => (bool)GetValue(ShowTimestampProperty);
            set => SetValue(ShowTimestampProperty, value);
        }

        public static readonly DependencyProperty ShowLevelProperty =
            DependencyProperty.Register(
                nameof(ShowLevel),
                typeof(bool),
                typeof(FacetLogViewer),
                new PropertyMetadata(true));

        public bool ShowLevel
        {
            get => (bool)GetValue(ShowLevelProperty);
            set => SetValue(ShowLevelProperty, value);
        }

        public static readonly DependencyProperty ShowSourceProperty =
            DependencyProperty.Register(
                nameof(ShowSource),
                typeof(bool),
                typeof(FacetLogViewer),
                new PropertyMetadata(true));

        public bool ShowSource
        {
            get => (bool)GetValue(ShowSourceProperty);
            set => SetValue(ShowSourceProperty, value);
        }

        public static readonly DependencyProperty ShowLineNumbersProperty =
            DependencyProperty.Register(
                nameof(ShowLineNumbers),
                typeof(bool),
                typeof(FacetLogViewer),
                new PropertyMetadata(true));

        public bool ShowLineNumbers
        {
            get => (bool)GetValue(ShowLineNumbersProperty);
            set => SetValue(ShowLineNumbersProperty, value);
        }

        public static readonly DependencyProperty ClearCommandProperty =
            DependencyProperty.Register(
                nameof(ClearCommand),
                typeof(ICommand),
                typeof(FacetLogViewer),
                new PropertyMetadata(null));

        public ICommand? ClearCommand
        {
            get => (ICommand?)GetValue(ClearCommandProperty);
            set => SetValue(ClearCommandProperty, value);
        }

        public static readonly DependencyProperty CopyCommandProperty =
            DependencyProperty.Register(
                nameof(CopyCommand),
                typeof(ICommand),
                typeof(FacetLogViewer),
                new PropertyMetadata(null));

        public ICommand? CopyCommand
        {
            get => (ICommand?)GetValue(CopyCommandProperty);
            set => SetValue(CopyCommandProperty, value);
        }

        public static readonly DependencyProperty FilteredItemsSourceProperty =
            DependencyProperty.Register(
                nameof(FilteredItemsSource),
                typeof(ICollectionView),
                typeof(FacetLogViewer),
                new PropertyMetadata(null));

        public ICollectionView? FilteredItemsSource
        {
            get => (ICollectionView?)GetValue(FilteredItemsSourceProperty);
            private set => SetValue(FilteredItemsSourceProperty, value);
        }

        #endregion

        #region Callbacks

        private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetLogViewer viewer)
            {
                if (e.NewValue is IEnumerable<FacetLogEntry> typed)
                {
                    viewer.Entries = typed;
                }
                else if (e.NewValue is IEnumerable enumerable)
                {
                    viewer.SetupCollectionView(enumerable);
                }
            }
        }

        private static void OnEntriesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetLogViewer viewer && e.NewValue is IEnumerable enumerable)
            {
                viewer.SetupCollectionView(enumerable);
            }
        }

        private static void OnFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetLogViewer viewer)
            {
                viewer._collectionView?.Refresh();
            }
        }

        #endregion

        private void SetupCollectionView(IEnumerable source)
        {
            if (_collectionView is INotifyCollectionChanged oldNcc)
            {
                oldNcc.CollectionChanged -= OnSourceCollectionChanged;
            }

            _collectionView = CollectionViewSource.GetDefaultView(source);
            if (_collectionView != null)
            {
                _collectionView.Filter = FilterPredicate;
                if (_collectionView is INotifyCollectionChanged newNcc)
                {
                    newNcc.CollectionChanged += OnSourceCollectionChanged;
                }
            }
            FilteredItemsSource = _collectionView;
        }

        private void OnSourceCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (AutoScroll && e.Action == NotifyCollectionChangedAction.Add)
            {
                ScrollToEnd();
            }
        }

        private bool FilterPredicate(object item)
        {
            if (item is FacetLogEntry entry)
            {
                if (entry.Level < MinLevel) return false;

                if (!string.IsNullOrWhiteSpace(FilterText))
                {
                    var ft = FilterText.Trim();
                    bool matchesMessage = entry.Message.Contains(ft, StringComparison.OrdinalIgnoreCase);
                    bool matchesSource = !string.IsNullOrEmpty(entry.Source) && entry.Source.Contains(ft, StringComparison.OrdinalIgnoreCase);
                    bool matchesException = !string.IsNullOrEmpty(entry.Exception) && entry.Exception.Contains(ft, StringComparison.OrdinalIgnoreCase);
                    return matchesMessage || matchesSource || matchesException;
                }
                return true;
            }
            else if (item is string s)
            {
                if (!string.IsNullOrWhiteSpace(FilterText))
                {
                    return s.Contains(FilterText.Trim(), StringComparison.OrdinalIgnoreCase);
                }
                return true;
            }

            return true;
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _scrollViewer = GetTemplateChild(PartScrollViewer) as ScrollViewer;
            _listView = GetTemplateChild(PartListView) as ListView;

            if (_listView != null && FilteredItemsSource != null)
            {
                _listView.ItemsSource = FilteredItemsSource;
            }
        }

        public void AddLog(string message, FacetLogLevel level = FacetLogLevel.Info, string? source = null, string? exception = null)
        {
            var entry = new FacetLogEntry(message, level, source, exception)
            {
                LineNumber = _internalEntries.Count + 1
            };
            _internalEntries.Add(entry);

            if (AutoScroll)
            {
                ScrollToEnd();
            }
        }

        public void AddLog(FacetLogEntry entry)
        {
            if (entry.LineNumber == 0)
            {
                entry.LineNumber = _internalEntries.Count + 1;
            }
            _internalEntries.Add(entry);

            if (AutoScroll)
            {
                ScrollToEnd();
            }
        }

        public void Clear()
        {
            if (Entries is IList list)
            {
                list.Clear();
            }
            else
            {
                _internalEntries.Clear();
            }
            _collectionView?.Refresh();
        }

        public void ScrollToEnd()
        {
            Dispatcher.InvokeAsync(() =>
            {
                if (_scrollViewer != null)
                {
                    _scrollViewer.ScrollToEnd();
                }
                else if (_listView != null && _listView.Items.Count > 0)
                {
                    _listView.ScrollIntoView(_listView.Items[^1]);
                }
            }, System.Windows.Threading.DispatcherPriority.Loaded);
        }

        public void CopyAllToClipboard()
        {
            try
            {
                var sb = new StringBuilder();
                if (_collectionView != null)
                {
                    foreach (var item in _collectionView)
                    {
                        sb.AppendLine(item.ToString());
                    }
                }
                Clipboard.SetText(sb.ToString());
            }
            catch
            {
                // Ignore clipboard access issues
            }
        }
    }
}
