using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Facet.Ui.Wpf.Controls
{
    public class FacetCommandItem : INotifyPropertyChanged
    {
        private string _title = string.Empty;
        private string? _description;
        private string? _category;
        private string? _shortcut;
        private Geometry? _icon;
        private ICommand? _command;
        private object? _commandParameter;
        private Action? _action;
        private object? _tag;

        public string Title
        {
            get => _title;
            set
            {
                if (_title != value)
                {
                    _title = value;
                    OnPropertyChanged(nameof(Title));
                }
            }
        }

        public string? Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        public string? Category
        {
            get => _category;
            set
            {
                if (_category != value)
                {
                    _category = value;
                    OnPropertyChanged(nameof(Category));
                }
            }
        }

        public string? Shortcut
        {
            get => _shortcut;
            set
            {
                if (_shortcut != value)
                {
                    _shortcut = value;
                    OnPropertyChanged(nameof(Shortcut));
                }
            }
        }

        public Geometry? Icon
        {
            get => _icon;
            set
            {
                if (_icon != value)
                {
                    _icon = value;
                    OnPropertyChanged(nameof(Icon));
                }
            }
        }

        public ICommand? Command
        {
            get => _command;
            set
            {
                if (_command != value)
                {
                    _command = value;
                    OnPropertyChanged(nameof(Command));
                }
            }
        }

        public object? CommandParameter
        {
            get => _commandParameter;
            set
            {
                if (_commandParameter != value)
                {
                    _commandParameter = value;
                    OnPropertyChanged(nameof(CommandParameter));
                }
            }
        }

        public Action? Action
        {
            get => _action;
            set
            {
                if (_action != value)
                {
                    _action = value;
                    OnPropertyChanged(nameof(Action));
                }
            }
        }

        public object? Tag
        {
            get => _tag;
            set
            {
                if (_tag != value)
                {
                    _tag = value;
                    OnPropertyChanged(nameof(Tag));
                }
            }
        }

        public FacetCommandItem() { }

        public FacetCommandItem(string title, Action action, string? category = null, string? shortcut = null, Geometry? icon = null)
        {
            Title = title;
            Action = action;
            Category = category;
            Shortcut = shortcut;
            Icon = icon;
        }

        public FacetCommandItem(string title, ICommand command, object? parameter = null, string? category = null, string? shortcut = null, Geometry? icon = null)
        {
            Title = title;
            Command = command;
            CommandParameter = parameter;
            Category = category;
            Shortcut = shortcut;
            Icon = icon;
        }

        public void Execute()
        {
            Action?.Invoke();
            if (Command != null && Command.CanExecute(CommandParameter))
            {
                Command.Execute(CommandParameter);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    [TemplatePart(Name = PartSearchBox, Type = typeof(TextBox))]
    [TemplatePart(Name = PartListBox, Type = typeof(ListBox))]
    [TemplatePart(Name = PartBackdrop, Type = typeof(UIElement))]
    public class FacetCommandPalette : Control
    {
        public const string PartSearchBox = "PART_SearchBox";
        public const string PartListBox = "PART_ListBox";
        public const string PartBackdrop = "PART_Backdrop";

        private TextBox? _searchBox;
        private ListBox? _listBox;
        private UIElement? _backdrop;
        private readonly ObservableCollection<FacetCommandItem> _internalCommands = new();
        private ICollectionView? _collectionView;

        static FacetCommandPalette()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(FacetCommandPalette),
                new FrameworkPropertyMetadata(typeof(FacetCommandPalette)));
        }

        public FacetCommandPalette()
        {
            Commands = _internalCommands;
            SetupCollectionView(Commands);

            CloseCommand = new RelayCommand(_ => IsOpen = false);
            ExecuteItemCommand = new RelayCommand(param =>
            {
                if (param is FacetCommandItem item)
                {
                    ExecuteItem(item);
                }
                else if (SelectedItem != null)
                {
                    ExecuteItem(SelectedItem);
                }
            });
        }

        #region Dependency Properties

        public static readonly DependencyProperty IsOpenProperty =
            DependencyProperty.Register(
                nameof(IsOpen),
                typeof(bool),
                typeof(FacetCommandPalette),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsOpenChanged));

        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }

        public static readonly DependencyProperty SearchTextProperty =
            DependencyProperty.Register(
                nameof(SearchText),
                typeof(string),
                typeof(FacetCommandPalette),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSearchTextChanged));

        public string SearchText
        {
            get => (string)GetValue(SearchTextProperty);
            set => SetValue(SearchTextProperty, value);
        }

        public static readonly DependencyProperty PlaceholderProperty =
            DependencyProperty.Register(
                nameof(Placeholder),
                typeof(string),
                typeof(FacetCommandPalette),
                new PropertyMetadata("Type a command or search..."));

        public string Placeholder
        {
            get => (string)GetValue(PlaceholderProperty);
            set => SetValue(PlaceholderProperty, value);
        }

        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register(
                nameof(ItemsSource),
                typeof(IEnumerable),
                typeof(FacetCommandPalette),
                new PropertyMetadata(null, OnItemsSourceChanged));

        public IEnumerable? ItemsSource
        {
            get => (IEnumerable?)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }

        public static readonly DependencyProperty CommandsProperty =
            DependencyProperty.Register(
                nameof(Commands),
                typeof(IEnumerable<FacetCommandItem>),
                typeof(FacetCommandPalette),
                new PropertyMetadata(null, OnCommandsChanged));

        public IEnumerable<FacetCommandItem> Commands
        {
            get => (IEnumerable<FacetCommandItem>)GetValue(CommandsProperty);
            set => SetValue(CommandsProperty, value);
        }

        public static readonly DependencyProperty SelectedItemProperty =
            DependencyProperty.Register(
                nameof(SelectedItem),
                typeof(FacetCommandItem),
                typeof(FacetCommandPalette),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public FacetCommandItem? SelectedItem
        {
            get => (FacetCommandItem?)GetValue(SelectedItemProperty);
            set => SetValue(SelectedItemProperty, value);
        }

        public static readonly DependencyProperty FilteredItemsProperty =
            DependencyProperty.Register(
                nameof(FilteredItems),
                typeof(ICollectionView),
                typeof(FacetCommandPalette),
                new PropertyMetadata(null));

        public ICollectionView? FilteredItems
        {
            get => (ICollectionView?)GetValue(FilteredItemsProperty);
            private set => SetValue(FilteredItemsProperty, value);
        }

        public static readonly DependencyProperty CloseOnExecuteProperty =
            DependencyProperty.Register(
                nameof(CloseOnExecute),
                typeof(bool),
                typeof(FacetCommandPalette),
                new PropertyMetadata(true));

        public bool CloseOnExecute
        {
            get => (bool)GetValue(CloseOnExecuteProperty);
            set => SetValue(CloseOnExecuteProperty, value);
        }

        public static readonly DependencyProperty CloseCommandProperty =
            DependencyProperty.Register(
                nameof(CloseCommand),
                typeof(ICommand),
                typeof(FacetCommandPalette),
                new PropertyMetadata(null));

        public ICommand? CloseCommand
        {
            get => (ICommand?)GetValue(CloseCommandProperty);
            set => SetValue(CloseCommandProperty, value);
        }

        public static readonly DependencyProperty ExecuteItemCommandProperty =
            DependencyProperty.Register(
                nameof(ExecuteItemCommand),
                typeof(ICommand),
                typeof(FacetCommandPalette),
                new PropertyMetadata(null));

        public ICommand? ExecuteItemCommand
        {
            get => (ICommand?)GetValue(ExecuteItemCommandProperty);
            set => SetValue(ExecuteItemCommandProperty, value);
        }

        public static readonly RoutedEvent CommandExecutedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(CommandExecuted),
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(FacetCommandPalette));

        public event RoutedEventHandler CommandExecuted
        {
            add => AddHandler(CommandExecutedEvent, value);
            remove => RemoveHandler(CommandExecutedEvent, value);
        }

        #endregion

        #region Callbacks

        private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetCommandPalette palette)
            {
                if ((bool)e.NewValue)
                {
                    palette.SearchText = string.Empty;
                    palette._collectionView?.Refresh();
                    palette.SelectFirstItem();
                    palette.FocusSearchBox();
                }
            }
        }

        private static void OnSearchTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetCommandPalette palette)
            {
                palette._collectionView?.Refresh();
                palette.SelectFirstItem();
            }
        }

        private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetCommandPalette palette)
            {
                if (e.NewValue is IEnumerable<FacetCommandItem> typed)
                {
                    palette.Commands = typed;
                }
                else if (e.NewValue is IEnumerable enumerable)
                {
                    palette.SetupCollectionView(enumerable);
                }
            }
        }

        private static void OnCommandsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FacetCommandPalette palette && e.NewValue is IEnumerable enumerable)
            {
                palette.SetupCollectionView(enumerable);
            }
        }

        #endregion

        private void SetupCollectionView(IEnumerable source)
        {
            _collectionView = CollectionViewSource.GetDefaultView(source);
            if (_collectionView != null)
            {
                _collectionView.Filter = FilterPredicate;
            }
            FilteredItems = _collectionView;
            SelectFirstItem();
        }

        private bool FilterPredicate(object item)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;

            var st = SearchText.Trim();
            if (item is FacetCommandItem cmd)
            {
                return cmd.Title.Contains(st, StringComparison.OrdinalIgnoreCase) ||
                       (!string.IsNullOrEmpty(cmd.Description) && cmd.Description.Contains(st, StringComparison.OrdinalIgnoreCase)) ||
                       (!string.IsNullOrEmpty(cmd.Category) && cmd.Category.Contains(st, StringComparison.OrdinalIgnoreCase)) ||
                       (!string.IsNullOrEmpty(cmd.Shortcut) && cmd.Shortcut.Contains(st, StringComparison.OrdinalIgnoreCase));
            }

            return item.ToString()?.Contains(st, StringComparison.OrdinalIgnoreCase) == true;
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (_searchBox != null)
            {
                _searchBox.PreviewKeyDown -= OnSearchBoxPreviewKeyDown;
            }

            if (_backdrop != null)
            {
                _backdrop.MouseDown -= OnBackdropMouseDown;
            }

            _searchBox = GetTemplateChild(PartSearchBox) as TextBox;
            _listBox = GetTemplateChild(PartListBox) as ListBox;
            _backdrop = GetTemplateChild(PartBackdrop) as UIElement;

            if (_searchBox != null)
            {
                _searchBox.PreviewKeyDown += OnSearchBoxPreviewKeyDown;
            }

            if (_backdrop != null)
            {
                _backdrop.MouseDown += OnBackdropMouseDown;
            }

            if (_listBox != null && FilteredItems != null)
            {
                _listBox.ItemsSource = FilteredItems;
            }

            if (IsOpen)
            {
                FocusSearchBox();
            }
        }

        private void OnBackdropMouseDown(object sender, MouseButtonEventArgs e)
        {
            IsOpen = false;
        }

        private void OnSearchBoxPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                IsOpen = false;
                e.Handled = true;
            }
            else if (e.Key == Key.Down)
            {
                MoveSelection(1);
                e.Handled = true;
            }
            else if (e.Key == Key.Up)
            {
                MoveSelection(-1);
                e.Handled = true;
            }
            else if (e.Key == Key.Enter)
            {
                if (SelectedItem != null)
                {
                    ExecuteItem(SelectedItem);
                }
                e.Handled = true;
            }
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);
            if (IsOpen && e.Key == Key.Escape)
            {
                IsOpen = false;
                e.Handled = true;
            }
        }

        private void MoveSelection(int delta)
        {
            if (_collectionView == null) return;

            var items = _collectionView.Cast<object>().ToList();
            if (items.Count == 0) return;

            int currentIndex = SelectedItem != null ? items.IndexOf(SelectedItem) : -1;
            int nextIndex = currentIndex + delta;

            if (nextIndex < 0) nextIndex = items.Count - 1;
            if (nextIndex >= items.Count) nextIndex = 0;

            SelectedItem = items[nextIndex] as FacetCommandItem;
            if (_listBox != null && SelectedItem != null)
            {
                _listBox.ScrollIntoView(SelectedItem);
            }
        }

        private void SelectFirstItem()
        {
            if (_collectionView != null)
            {
                var first = _collectionView.Cast<object>().FirstOrDefault() as FacetCommandItem;
                SelectedItem = first;
            }
        }

        private void FocusSearchBox()
        {
            Dispatcher.InvokeAsync(() =>
            {
                _searchBox?.Focus();
                _searchBox?.SelectAll();
            }, System.Windows.Threading.DispatcherPriority.Input);
        }

        public void ExecuteItem(FacetCommandItem item)
        {
            item.Execute();
            RaiseEvent(new RoutedEventArgs(CommandExecutedEvent, this));

            if (CloseOnExecute)
            {
                IsOpen = false;
            }
        }

        public void AddCommand(string title, Action action, string? category = null, string? shortcut = null, Geometry? icon = null)
        {
            _internalCommands.Add(new FacetCommandItem(title, action, category, shortcut, icon));
            _collectionView?.Refresh();
        }

        public void AddCommand(FacetCommandItem commandItem)
        {
            _internalCommands.Add(commandItem);
            _collectionView?.Refresh();
        }

        public void Show()
        {
            IsOpen = true;
        }

        public void Hide()
        {
            IsOpen = false;
        }
    }
}
