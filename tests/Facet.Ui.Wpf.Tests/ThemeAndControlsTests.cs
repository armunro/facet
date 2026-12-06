using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Xunit;
using Facet.Ui.Wpf.Controls;
using Facet.Ui.Wpf.Demo.Views;

namespace VellumUi.Tests
{
    public class ThemeAndControlsTests
    {
        private static readonly System.Windows.Threading.Dispatcher s_staDispatcher;

        static ThemeAndControlsTests()
        {
            var tcs = new System.Threading.Tasks.TaskCompletionSource<System.Windows.Threading.Dispatcher>();
            var thread = new Thread(() =>
            {
                if (Application.Current == null)
                {
                    var app = new Application
                    {
                        ShutdownMode = ShutdownMode.OnExplicitShutdown
                    };
                }

                if (Application.Current != null && !Application.Current.Resources.MergedDictionaries.Any(d => d.Source?.OriginalString.Contains("FacetTheme.xaml") == true))
                {
                    Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary
                    {
                        Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                    });
                }

                tcs.SetResult(System.Windows.Threading.Dispatcher.CurrentDispatcher);
                System.Windows.Threading.Dispatcher.Run();
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.IsBackground = true;
            thread.Start();

            s_staDispatcher = tcs.Task.GetAwaiter().GetResult();
        }

        private void RunInSta(Action action)
        {
            s_staDispatcher.Invoke(action);
        }

        [Fact]
        public void Test_FacetTheme_LoadsResourceDictionariesAndColors()
        {
            RunInSta(() =>
            {
                var dict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/Colors.xaml", UriKind.Absolute)
                };

                Assert.NotNull(dict);
                Assert.True(dict.Contains("Facet.Wpf.Ui.Color.Background.Canvas"));
                Assert.True(dict.Contains("Facet.Wpf.Ui.Color.Background.App"));
                Assert.True(dict.Contains("Facet.Wpf.Ui.Color.Background.Surface"));
                Assert.True(dict.Contains("Facet.Wpf.Ui.ColorPrimary"));
                Assert.True(dict.Contains("Facet.Wpf.Ui.ColorSecondary"));
                Assert.True(dict.Contains("Facet.Wpf.Ui.ColorForeground.Primary"));
                Assert.True(dict.Contains("Facet.Wpf.Ui.ColorForeground.VibrantCyan"));

                // Verify Dark Gray palette
                var appBg = (Color)dict["Facet.Wpf.Ui.Color.Background.App"];
                Assert.Equal(0x18, appBg.R);
                Assert.Equal(0x18, appBg.G);
                Assert.Equal(0x1B, appBg.B);

                // Verify Primary Cyan palette
                var primary = (Color)dict["Facet.Wpf.Ui.ColorPrimary"];
                Assert.Equal(0x0E, primary.R);
                Assert.Equal(0xA5, primary.G);
                Assert.Equal(0xE9, primary.B);

                // Verify Secondary Violet palette
                var secondary = (Color)dict["Facet.Wpf.Ui.ColorSecondary"];
                Assert.Equal(0x8B, secondary.R);
                Assert.Equal(0x5C, secondary.G);
                Assert.Equal(0xF6, secondary.B);

                // Verify Shared Colors and Aliases
                Assert.True(dict.Contains("BackgroundColor"));
                Assert.True(dict.Contains("SurfaceColor"));
                Assert.True(dict.Contains("PrimaryColor"));
                Assert.True(dict.Contains("ForegroundColor"));
                Assert.True(dict.Contains("SecondaryForegroundColor"));
                Assert.True(dict.Contains("BorderColor"));

                Assert.True(dict.Contains("BackgroundBrush"));
                Assert.True(dict.Contains("SurfaceBrush"));
                Assert.True(dict.Contains("PrimaryBrush"));
                Assert.True(dict.Contains("ForegroundBrush"));
                Assert.True(dict.Contains("SecondaryForegroundBrush"));
                Assert.True(dict.Contains("BorderBrush"));

                Assert.True(dict.Contains("Facet.Wpf.Ui.Brush.Text.Primary"));
                Assert.True(dict.Contains("Facet.Wpf.Ui.Brush.Text.Secondary"));
                Assert.True(dict.Contains("Facet.Wpf.Ui.Brush.Text.Muted"));
                Assert.True(dict.Contains("Facet.Wpf.Ui.Brush.Background.Card"));
            });
        }

        [Fact]
        public void Test_FacetTheme_SupplementaryIcons_Present()
        {
            RunInSta(() =>
            {
                var dict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/Icons.xaml", UriKind.Absolute)
                };

                Assert.NotNull(dict);
                Assert.True(dict.Contains("Facet.Wpf.Ui.Icon.Geometry.Camera"));
                Assert.True(dict.Contains("Facet.Wpf.Ui.Icon.Geometry.Save"));
                Assert.True(dict.Contains("Facet.Wpf.Ui.Icon.Geometry.RotateCcw"));

                var cameraGeom = dict["Facet.Wpf.Ui.Icon.Geometry.Camera"] as Geometry;
                var saveGeom = dict["Facet.Wpf.Ui.Icon.Geometry.Save"] as Geometry;
                var rotateGeom = dict["Facet.Wpf.Ui.Icon.Geometry.RotateCcw"] as Geometry;

                Assert.NotNull(cameraGeom);
                Assert.NotNull(saveGeom);
                Assert.NotNull(rotateGeom);
            });
        }

        [Fact]
        public void Test_FacetTheme_MinimalMarginsAndBorderRadiuses()
        {
            RunInSta(() =>
            {
                var dict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/Dimensions.xaml", UriKind.Absolute)
                };

                Assert.NotNull(dict);
                Assert.True(dict.Contains("Facet.Wpf.Ui.CornerRadius.Default"));
                Assert.True(dict.Contains("Facet.Wpf.Ui.Padding.Button"));
                Assert.True(dict.Contains("Facet.Wpf.Ui.Padding.Default"));

                var cornerRadius = (CornerRadius)dict["Facet.Wpf.Ui.CornerRadius.Default"];
                Assert.True(cornerRadius.TopLeft <= 2.0, "Border radius should be minimal (<= 2px)");
                Assert.Equal(2.0, cornerRadius.TopLeft);

                var btnPadding = (Thickness)dict["Facet.Wpf.Ui.Padding.Button"];
                Assert.True(btnPadding.Top <= 4.0, "Button vertical padding should be minimal for density");
            });
        }

        [Fact]
        public void Test_FacetBadge_TemplateApplication()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var badgeStyle = themeDict[typeof(FacetBadge)] as Style;
                Assert.NotNull(badgeStyle);

                foreach (var variant in Enum.GetValues<FacetBadgeVariant>())
                {
                    var badge = new FacetBadge
                    {
                        Content = $"Badge {variant}",
                        Variant = variant,
                        Style = badgeStyle
                    };
                    badge.Resources.MergedDictionaries.Add(themeDict);
                    badge.ApplyTemplate();
                    badge.Measure(new Size(100, 100));
                    badge.Arrange(new Rect(0, 0, 100, 100));
                    badge.UpdateLayout();
                    Assert.True(badge.DesiredSize.Width > 0);
                }
            });
        }

        [Fact]
        public void Test_FacetCard_PropertiesAndDefaults()
        {
            RunInSta(() =>
            {
                var card = new FacetCard
                {
                    Header = "SYSTEM STATUS",
                    Subtitle = "Cluster Alpha",
                    ShowTopAccent = true
                };

                Assert.Equal("SYSTEM STATUS", card.Header);
                Assert.Equal("Cluster Alpha", card.Subtitle);
                Assert.True(card.ShowTopAccent);
                Assert.Equal(new CornerRadius(2), card.CornerRadius);
            });
        }

        [Fact]
        public void Test_FacetToggleSwitch_StateTransitions()
        {
            RunInSta(() =>
            {
                var toggle = new FacetToggleSwitch();
                Assert.False(toggle.IsChecked);
                Assert.Equal("ON", toggle.OnContent);
                Assert.Equal("OFF", toggle.OffContent);

                toggle.IsChecked = true;
                Assert.True(toggle.IsChecked);
            });
        }

        [Fact]
        public void Test_FacetSearchBox_ClearCommand()
        {
            RunInSta(() =>
            {
                var search = new FacetSearchBox
                {
                    Text = "Sample Search Query"
                };

                Assert.Equal("Sample Search Query", search.Text);
                Assert.NotNull(search.ClearCommand);
                Assert.True(search.ClearCommand.CanExecute(null));

                search.ClearCommand.Execute(null);
                Assert.Equal(string.Empty, search.Text);

                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };
                search.Resources.MergedDictionaries.Add(themeDict);
                search.Style = (Style)themeDict[typeof(FacetSearchBox)];
                search.ApplyTemplate();
                search.Measure(new Size(200, 32));
                search.Arrange(new Rect(0, 0, 200, 32));
                search.UpdateLayout();
                Assert.True(search.DesiredSize.Width > 0);
            });
        }

        [Fact]
        public void Test_FacetLeftNav_ItemSelection()
        {
            RunInSta(() =>
            {
                var nav = new FacetLeftNav();
                var item1 = new FacetNavItem { Header = "Dashboard" };
                var item2 = new FacetNavItem { Header = "Settings" };
                nav.Items.Add(item1);
                nav.Items.Add(item2);

                Assert.False(nav.IsCompact);
                Assert.Equal(48.0, nav.CompactWidth);
                Assert.Equal(220.0, nav.ExpandedWidth);

                item1.IsSelected = true;
                Assert.True(item1.IsSelected);
            });
        }

        [Fact]
        public void Test_FacetTopMenu_Properties()
        {
            RunInSta(() =>
            {
                var topMenu = new FacetTopMenu();
                var topItem = new FacetTopMenuItem { Header = "File", IsActive = true };
                topMenu.Items.Add(topItem);

                Assert.Single(topMenu.Items);
                Assert.True(topItem.IsActive);
            });
        }

        [Fact]
        public void Test_FacetStatusIndicator_Defaults()
        {
            RunInSta(() =>
            {
                var indicator = new FacetStatusIndicator();
                Assert.Equal(FacetStatusType.Online, indicator.Status);
                Assert.Equal(8.0, indicator.Size);
                Assert.False(indicator.IsPulsing);

                indicator.Status = FacetStatusType.Busy;
                indicator.IsPulsing = true;
                Assert.Equal(FacetStatusType.Busy, indicator.Status);
                Assert.True(indicator.IsPulsing);
            });
        }

        [Fact]
        public void Test_DataGrid_InitializationWithVellumTheme()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var grid = new DataGrid();
                grid.Resources.MergedDictionaries.Add(themeDict);
                grid.Style = (Style)themeDict[typeof(DataGrid)];
                grid.BeginInit();
                grid.EndInit();

                Assert.NotNull(grid.AlternatingRowBackground);
                Assert.NotNull(grid.RowHeaderStyle);
                Assert.NotNull(grid.ColumnHeaderStyle);
                Assert.Equal(20.0, grid.RowHeaderWidth);

                Assert.NotNull(themeDict[typeof(DataGridRowHeader)]);
                Assert.NotNull(themeDict["Facet.Wpf.Ui.Style.DataGridRowHeader"]);

                var rowHeader = new DataGridRowHeader();
                rowHeader.Resources.MergedDictionaries.Add(themeDict);
                rowHeader.Style = (Style)themeDict[typeof(DataGridRowHeader)];
                rowHeader.ApplyTemplate();
                Assert.NotNull(rowHeader.Style);
            });
        }

        [Fact]
        public void Test_ProgressBar_SlimAndBarGraphStyles()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                // Standard / Slim ProgressBar
                Assert.NotNull(themeDict[typeof(ProgressBar)]);
                Assert.NotNull(themeDict["Facet.Wpf.Ui.Style.ProgressBar"]);
                Assert.NotNull(themeDict["Facet.Wpf.Ui.Style.ProgressBar.Slim"]);

                var slimProgress = new ProgressBar
                {
                    Value = 45,
                    Maximum = 100
                };
                slimProgress.Resources.MergedDictionaries.Add(themeDict);
                slimProgress.Style = (Style)themeDict["Facet.Wpf.Ui.Style.ProgressBar.Slim"];
                slimProgress.ApplyTemplate();
                slimProgress.Measure(new Size(200, 10));
                slimProgress.Arrange(new Rect(0, 0, 200, 10));
                slimProgress.UpdateLayout();
                Assert.NotNull(slimProgress.Style);

                // BarGraph / Segmented ProgressBar Style
                Assert.NotNull(themeDict["Facet.Wpf.Ui.Style.ProgressBar.BarGraph"]);
                Assert.NotNull(themeDict["Facet.Wpf.Ui.Style.ProgressBar.Segmented"]);

                var barGraphProgress = new ProgressBar
                {
                    Value = 75,
                    Maximum = 100,
                    Style = (Style)themeDict["Facet.Wpf.Ui.Style.ProgressBar.BarGraph"]
                };
                barGraphProgress.Resources.MergedDictionaries.Add(themeDict);
                barGraphProgress.ApplyTemplate();
                barGraphProgress.Measure(new Size(200, 16));
                barGraphProgress.Arrange(new Rect(0, 0, 200, 16));
                barGraphProgress.UpdateLayout();
                Assert.NotNull(barGraphProgress.Style);

                // VellumProgressBar Control
                Assert.NotNull(themeDict[typeof(FacetProgressBar)]);
                Assert.NotNull(themeDict["Facet.Wpf.Ui.Style.VellumProgressBar"]);

                var facetBar = new FacetProgressBar
                {
                    Value = 60,
                    Maximum = 100,
                    ProgressStyle = FacetProgressStyle.BarGraph
                };
                facetBar.Resources.MergedDictionaries.Add(themeDict);
                facetBar.Style = (Style)themeDict[typeof(FacetProgressBar)];
                facetBar.ApplyTemplate();
                facetBar.Measure(new Size(200, 16));
                facetBar.Arrange(new Rect(0, 0, 200, 16));
                facetBar.UpdateLayout();
                Assert.Equal(FacetProgressStyle.BarGraph, facetBar.ProgressStyle);

                // Indeterminate ProgressBar Testing
                var indeterminateProgress = new ProgressBar
                {
                    IsIndeterminate = true,
                    Style = (Style)themeDict["Facet.Wpf.Ui.Style.ProgressBar"]
                };
                indeterminateProgress.Resources.MergedDictionaries.Add(themeDict);
                indeterminateProgress.ApplyTemplate();
                indeterminateProgress.Measure(new Size(200, 6));
                indeterminateProgress.Arrange(new Rect(0, 0, 200, 6));
                indeterminateProgress.UpdateLayout();
                Assert.True(indeterminateProgress.IsIndeterminate);

                var indeterminateBarGraph = new ProgressBar
                {
                    IsIndeterminate = true,
                    Style = (Style)themeDict["Facet.Wpf.Ui.Style.ProgressBar.BarGraph"]
                };
                indeterminateBarGraph.Resources.MergedDictionaries.Add(themeDict);
                indeterminateBarGraph.ApplyTemplate();
                indeterminateBarGraph.Measure(new Size(200, 14));
                indeterminateBarGraph.Arrange(new Rect(0, 0, 200, 14));
                indeterminateBarGraph.UpdateLayout();
                Assert.True(indeterminateBarGraph.IsIndeterminate);
            });
        }

        [Fact]
        public void Test_Slider_StyleAndCustomForegroundTrack()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                Assert.NotNull(themeDict[typeof(Slider)]);
                Assert.NotNull(themeDict["Facet.Wpf.Ui.Style.Slider"]);
                Assert.NotNull(themeDict["Facet.Wpf.Ui.Brush.Secondary"]);

                var violetBrush = (Brush)themeDict["Facet.Wpf.Ui.Brush.Secondary"];

                var slider = new Slider
                {
                    Value = 85,
                    Minimum = 0,
                    Maximum = 100,
                    Foreground = violetBrush
                };
                slider.Resources.MergedDictionaries.Add(themeDict);
                slider.Style = (Style)themeDict["Facet.Wpf.Ui.Style.Slider"];
                slider.ApplyTemplate();
                slider.Measure(new Size(200, 24));
                slider.Arrange(new Rect(0, 0, 200, 24));
                slider.UpdateLayout();

                Assert.Equal(violetBrush, slider.Foreground);
                Assert.True(slider.DesiredSize.Height > 0);
            });
        }

        [Fact]
        public void Test_Typography_TextBlockStyles()
        {
            RunInSta(() =>
            {
                var typoDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/Typography.xaml", UriKind.Absolute)
                };

                Assert.NotNull(typoDict);
                Assert.NotNull(typoDict["Facet.Wpf.Ui.Style.TextBlock.Body"]);
                Assert.NotNull(typoDict["Facet.Wpf.Ui.Style.TextBlock.Secondary"]);
                Assert.NotNull(typoDict["Facet.Wpf.Ui.Style.TextBlock.Heading"]);

                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                Assert.NotNull(themeDict[typeof(TextBlock)]);

                var textBlock = new TextBlock
                {
                    Style = (Style)typoDict["Facet.Wpf.Ui.Style.TextBlock.Body"],
                    Text = "Test Body Text"
                };

                Assert.NotNull(textBlock.Style);
            });
        }

        [Fact]
        public void Test_DemoViews_InitializationWithVellumTheme()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var views = new (string Name, Func<FrameworkElement> Factory)[]
                {
                    ("Dashboard", () => new DashboardView()),
                    ("Buttons", () => new ButtonsView()),
                    ("Inputs", () => new InputsView()),
                    ("DataTables", () => new DataTablesView()),
                    ("Navigation", () => new NavigationDemoView()),
                    ("Cards", () => new CardsContainersView()),
                    ("DesignSystem", () => new DesignSystemView()),
                    ("EmailClient", () => new EmailClientView()),
                    ("DeveloperTools", () => new DeveloperToolsView()),
                    ("MainWindow", () => new Facet.Ui.Wpf.Demo.MainWindow())
                };

                foreach (var (name, factory) in views)
                {
                    var view = factory();
                    Assert.NotNull(view);
                    view.Resources.MergedDictionaries.Add(themeDict);
                    view.Measure(new Size(1200, 800));
                    view.Arrange(new Rect(0, 0, 1200, 800));
                    view.UpdateLayout();
                }

                // Dispatch pending layout and render operations
                var frame = new System.Windows.Threading.DispatcherFrame();
                System.Windows.Threading.Dispatcher.CurrentDispatcher.BeginInvoke(
                    System.Windows.Threading.DispatcherPriority.Background,
                    new Action(() => frame.Continue = false));
                System.Windows.Threading.Dispatcher.PushFrame(frame);
            });
        }

        [Fact]
        public void Test_MainWindow_InitialViewState()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var window = new Facet.Ui.Wpf.Demo.MainWindow();
                window.Resources.MergedDictionaries.Add(themeDict);
                window.Show();
                window.Measure(new Size(1180, 740));
                window.Arrange(new Rect(0, 0, 1180, 740));
                window.UpdateLayout();

                System.Console.WriteLine($"[DEBUG_LOG] window.Content: {window.Content?.GetType().FullName ?? "null"}");
                System.Console.WriteLine($"[DEBUG_LOG] VisualChildrenCount: {VisualTreeHelper.GetChildrenCount(window)}");
                DumpVisualTree(window, 0);

                var vm = window.DataContext as Facet.Ui.Wpf.Demo.ViewModels.MainViewModel;
                Assert.NotNull(vm);
                Assert.Equal("Dashboard", vm.SelectedSection);

                var sections = new[] { "Dashboard", "Buttons", "Inputs", "DataTables", "NavigationDemo", "CardsContainers", "DesignSystem", "EmailClient" };
                foreach (var sectionName in sections)
                {
                    vm.SelectedSection = sectionName;
                    window.Measure(new Size(1180, 740));
                    window.Arrange(new Rect(0, 0, 1180, 740));
                    window.UpdateLayout();
                }
                vm.SelectedSection = "Dashboard";
                window.UpdateLayout();

                // Find DashboardView in visual tree
                var dashboard = FindVisualChild<DashboardView>(window);
                Assert.NotNull(dashboard);
                Assert.Equal(Visibility.Visible, dashboard.Visibility);

                // Navigate to EmailClient section and verify EmailClientView is Visible and Dashboard is Collapsed
                vm.NavigateCommand.Execute("EmailClient");
                window.UpdateLayout();
                var emailView = FindVisualChild<EmailClientView>(window);
                Assert.NotNull(emailView);
                Assert.Equal(Visibility.Visible, emailView.Visibility);
                Assert.Equal(Visibility.Collapsed, dashboard.Visibility);

                // Switch back to Dashboard
                vm.NavigateCommand.Execute("Dashboard");
                window.UpdateLayout();
                Assert.Equal(Visibility.Visible, dashboard.Visibility);
                Assert.Equal(Visibility.Collapsed, emailView.Visibility);

                // Test Window Maximized and Restore transitions
                window.WindowState = WindowState.Maximized;
                Assert.Equal(WindowState.Maximized, window.WindowState);
                var windowRoot = window.Template.FindName("PART_WindowRoot", window) as Border;
                Assert.NotNull(windowRoot);
                Assert.True(windowRoot.Margin.Left > 0);
                Assert.True(windowRoot.Margin.Top > 0);
                Assert.Equal(new Thickness(0), windowRoot.BorderThickness);

                window.WindowState = WindowState.Normal;
                Assert.Equal(WindowState.Normal, window.WindowState);
                Assert.Equal(new Thickness(0), windowRoot.Margin);
                Assert.Equal(window.BorderThickness, windowRoot.BorderThickness);

                window.Close();
            });
        }

        [Fact]
        public void Test_FacetNav_VisualHierarchyAndSections()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var nav = new FacetLeftNav();
                nav.Resources.MergedDictionaries.Add(themeDict);

                var section = new FacetNavSection { Header = "TEST SECTION" };
                section.Resources.MergedDictionaries.Add(themeDict);

                var item1 = new FacetNavItem { Header = "Item 1", IsSelected = true };
                var item2 = new FacetNavItem { Header = "Item 2" };
                item1.Resources.MergedDictionaries.Add(themeDict);
                item2.Resources.MergedDictionaries.Add(themeDict);

                nav.Items.Add(section);
                nav.Items.Add(item1);
                nav.Items.Add(item2);

                nav.ApplyTemplate();
                nav.Measure(new Size(200, 400));
                nav.Arrange(new Rect(0, 0, 200, 400));
                nav.UpdateLayout();

                Assert.True(item1.IsSelected);
                Assert.False(item2.IsSelected);
                Assert.Equal("TEST SECTION", section.Header);

                // Test compact mode
                nav.IsCompact = true;
                nav.Measure(new Size(48, 400));
                nav.Arrange(new Rect(0, 0, 48, 400));
                nav.UpdateLayout();
                Assert.True(nav.IsCompact);
            });
        }

        [Fact]
        public void Test_FacetNavSection_And_NavItem_CompactProperties()
        {
            RunInSta(() =>
            {
                var section = new FacetNavSection { Header = "GROUP 1", IsCompact = true };
                Assert.True(section.IsCompact);
                Assert.Equal("GROUP 1", section.Header);

                var item = new FacetNavItem { Header = "Home", IsCompact = true };
                Assert.True(item.IsCompact);
                Assert.Equal("Home", item.Header);
            });
        }

        [Fact]
        public void Test_FacetTag_PropertiesAndEvents()
        {
            RunInSta(() =>
            {
                var tag = new FacetTag
                {
                    Content = "Kubernetes",
                    IsSelectable = true,
                    IsRemovable = true,
                    IsSelected = false
                };

                Assert.Equal("Kubernetes", tag.Content);
                Assert.True(tag.IsSelectable);
                Assert.True(tag.IsRemovable);
                Assert.False(tag.IsSelected);

                bool closedEventFired = false;
                tag.Closed += (s, e) => closedEventFired = true;

                tag.Close();
                Assert.True(closedEventFired);

                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };
                tag.Resources.MergedDictionaries.Add(themeDict);
                tag.Style = (Style)themeDict[typeof(FacetTag)];
                tag.ApplyTemplate();
                tag.Measure(new Size(120, 24));
                tag.Arrange(new Rect(0, 0, 120, 24));
                tag.UpdateLayout();
                Assert.True(tag.DesiredSize.Width > 0);
            });
        }

        [Fact]
        public void Test_FacetSegmentedControl_ItemsAndSelection()
        {
            RunInSta(() =>
            {
                var control = new FacetSegmentedControl();
                var item1 = new FacetSegmentedItem { Content = "Day", IsChecked = true };
                var item2 = new FacetSegmentedItem { Content = "Week", BadgeText = "7" };
                var item3 = new FacetSegmentedItem { Content = "Month" };

                control.Items.Add(item1);
                control.Items.Add(item2);
                control.Items.Add(item3);

                Assert.Equal(3, control.Items.Count);
                Assert.True(item1.IsChecked);
                Assert.Equal("7", item2.BadgeText);

                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };
                control.Resources.MergedDictionaries.Add(themeDict);
                item1.Resources.MergedDictionaries.Add(themeDict);
                item2.Resources.MergedDictionaries.Add(themeDict);
                item3.Resources.MergedDictionaries.Add(themeDict);

                control.ApplyTemplate();
                control.Measure(new Size(200, 32));
                control.Arrange(new Rect(0, 0, 200, 32));
                control.UpdateLayout();
                Assert.True(control.DesiredSize.Width > 0);
            });
        }

        [Fact]
        public void Test_FacetStatCard_PropertiesAndLayout()
        {
            RunInSta(() =>
            {
                var stat = new FacetStatCard
                {
                    Title = "CPU LOAD",
                    Value = "42.5",
                    Unit = "%",
                    TrendText = "+3.1%",
                    TrendDirection = FacetTrendDirection.Up,
                    Description = "peak workload",
                    ShowTopAccent = true
                };

                Assert.Equal("CPU LOAD", stat.Title);
                Assert.Equal("42.5", stat.Value);
                Assert.Equal("%", stat.Unit);
                Assert.Equal("+3.1%", stat.TrendText);
                Assert.Equal(FacetTrendDirection.Up, stat.TrendDirection);
                Assert.True(stat.ShowTopAccent);

                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };
                stat.Resources.MergedDictionaries.Add(themeDict);
                stat.Style = (Style)themeDict[typeof(FacetStatCard)];
                stat.ApplyTemplate();
                stat.Measure(new Size(200, 100));
                stat.Arrange(new Rect(0, 0, 200, 100));
                stat.UpdateLayout();
                Assert.True(stat.DesiredSize.Height > 0);
            });
        }

        [Fact]
        public void Test_FacetCallout_PropertiesAndDismiss()
        {
            RunInSta(() =>
            {
                var callout = new FacetCallout
                {
                    Title = "Maintenance Notice",
                    Content = "Cluster updates in progress",
                    Severity = FacetCalloutSeverity.Warning,
                    IsDismissible = true
                };

                Assert.Equal("Maintenance Notice", callout.Title);
                Assert.Equal("Cluster updates in progress", callout.Content);
                Assert.Equal(FacetCalloutSeverity.Warning, callout.Severity);
                Assert.True(callout.IsDismissible);
                Assert.Equal(Visibility.Visible, callout.Visibility);

                bool dismissedEventFired = false;
                callout.Dismissed += (s, e) => dismissedEventFired = true;

                callout.Dismiss();
                Assert.True(dismissedEventFired);
                Assert.Equal(Visibility.Collapsed, callout.Visibility);

                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };
                callout.Resources.MergedDictionaries.Add(themeDict);
                callout.Style = (Style)themeDict[typeof(FacetCallout)];
                callout.ApplyTemplate();
                callout.Measure(new Size(300, 60));
                callout.Arrange(new Rect(0, 0, 300, 60));
                callout.UpdateLayout();
            });
        }

        [Fact]
        public void Test_Controls_CornerRadius_And_TemplateInstantiation()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                // FacetCard
                var card = new FacetCard { Header = "Card Header", Content = "Card Content" };
                card.Resources.MergedDictionaries.Add(themeDict);
                card.Style = (Style)themeDict[typeof(FacetCard)];
                card.ApplyTemplate();
                card.Measure(new Size(200, 100));
                card.Arrange(new Rect(0, 0, 200, 100));
                card.UpdateLayout();
                Assert.Equal(new CornerRadius(2), card.CornerRadius);

                // FacetBadge
                var badge = new FacetBadge { Content = "TEST" };
                badge.Resources.MergedDictionaries.Add(themeDict);
                badge.Style = (Style)themeDict[typeof(FacetBadge)];
                badge.ApplyTemplate();
                badge.Measure(new Size(100, 30));
                badge.Arrange(new Rect(0, 0, 100, 30));
                badge.UpdateLayout();
                Assert.Equal(new CornerRadius(2), badge.CornerRadius);

                // FacetTag
                var tag = new FacetTag { Content = "Tag Content" };
                tag.Resources.MergedDictionaries.Add(themeDict);
                tag.Style = (Style)themeDict[typeof(FacetTag)];
                tag.ApplyTemplate();
                tag.Measure(new Size(100, 30));
                tag.Arrange(new Rect(0, 0, 100, 30));
                tag.UpdateLayout();
                Assert.Equal(new CornerRadius(2), tag.CornerRadius);

                // FacetSegmentedControl & FacetSegmentedItem
                var segCtrl = new FacetSegmentedControl();
                var segItem = new FacetSegmentedItem { Content = "Item 1" };
                segCtrl.Items.Add(segItem);
                segCtrl.Resources.MergedDictionaries.Add(themeDict);
                segItem.Resources.MergedDictionaries.Add(themeDict);
                segCtrl.Style = (Style)themeDict[typeof(FacetSegmentedControl)];
                segItem.Style = (Style)themeDict[typeof(FacetSegmentedItem)];
                segCtrl.ApplyTemplate();
                segItem.ApplyTemplate();
                segCtrl.Measure(new Size(200, 40));
                segCtrl.Arrange(new Rect(0, 0, 200, 40));
                segCtrl.UpdateLayout();
                Assert.Equal(new CornerRadius(2), segCtrl.CornerRadius);
                Assert.Equal(new CornerRadius(2), segItem.CornerRadius);

                // FacetStatCard
                var statCard = new FacetStatCard { Title = "STAT", Value = "100" };
                statCard.Resources.MergedDictionaries.Add(themeDict);
                statCard.Style = (Style)themeDict[typeof(FacetStatCard)];
                statCard.ApplyTemplate();
                statCard.Measure(new Size(200, 100));
                statCard.Arrange(new Rect(0, 0, 200, 100));
                statCard.UpdateLayout();
                Assert.Equal(new CornerRadius(2), statCard.CornerRadius);

                // FacetCallout
                var callout = new FacetCallout { Title = "Callout Title" };
                callout.Resources.MergedDictionaries.Add(themeDict);
                callout.Style = (Style)themeDict[typeof(FacetCallout)];
                callout.ApplyTemplate();
                callout.Measure(new Size(300, 60));
                callout.Arrange(new Rect(0, 0, 300, 60));
                callout.UpdateLayout();
                Assert.Equal(new CornerRadius(2), callout.CornerRadius);

                // FacetTabControl & FacetTabPage
                var tabCtrl = new FacetTabControl();
                var tabPage = new FacetTabPage { Header = "Page 1", Content = "Page Content", Icon = Geometry.Parse("M0,0 L10,10"), BadgeText = "NEW", IsClosable = true };
                tabCtrl.Items.Add(tabPage);
                tabCtrl.Resources.MergedDictionaries.Add(themeDict);
                tabPage.Resources.MergedDictionaries.Add(themeDict);
                tabCtrl.Style = (Style)themeDict[typeof(FacetTabControl)];
                tabPage.Style = (Style)themeDict[typeof(FacetTabPage)];
                tabCtrl.ApplyTemplate();
                tabPage.ApplyTemplate();
                tabCtrl.Measure(new Size(400, 200));
                tabCtrl.Arrange(new Rect(0, 0, 400, 200));
                tabCtrl.UpdateLayout();
                Assert.Equal(new CornerRadius(2), tabCtrl.CornerRadius);
                Assert.Equal(new CornerRadius(2), tabPage.CornerRadius);

                // FacetButtonGroup
                var btnGroup = new FacetButtonGroup();
                var btn1 = new Button { Content = "Btn 1" };
                var btn2 = new Button { Content = "Btn 2" };
                btnGroup.Items.Add(btn1);
                btnGroup.Items.Add(btn2);
                btnGroup.Resources.MergedDictionaries.Add(themeDict);
                btnGroup.Style = (Style)themeDict[typeof(FacetButtonGroup)];
                btnGroup.ApplyTemplate();
                btnGroup.Measure(new Size(200, 40));
                btnGroup.Arrange(new Rect(0, 0, 200, 40));
                btnGroup.UpdateLayout();
                Assert.Equal(new CornerRadius(2), btnGroup.CornerRadius);
            });
        }

        [Fact]
        public void Test_FacetTabControl_PropertiesAndStyles()
        {
            RunInSta(() =>
            {
                var tabControl = new FacetTabControl
                {
                    TabStyle = FacetTabStyle.Pill,
                    ShowAddButton = true,
                    AddTabToolTip = "Add New Workspace"
                };

                Assert.Equal(FacetTabStyle.Pill, tabControl.TabStyle);
                Assert.True(tabControl.ShowAddButton);
                Assert.Equal("Add New Workspace", tabControl.AddTabToolTip);
                Assert.Equal(new CornerRadius(2), tabControl.CornerRadius);

                var page1 = new FacetTabPage
                {
                    Header = "Overview",
                    BadgeText = "Active",
                    IsClosable = false
                };

                var page2 = new FacetTabItem
                {
                    Header = "Logs",
                    BadgeText = "12",
                    IsClosable = true
                };

                tabControl.Items.Add(page1);
                tabControl.Items.Add(page2);

                Assert.Equal(2, tabControl.Items.Count);
                Assert.False(page1.IsClosable);
                Assert.True(page2.IsClosable);
                Assert.Equal("Active", page1.BadgeText);
                Assert.Equal("12", page2.BadgeText);
            });
        }

        [Fact]
        public void Test_FacetTabPage_CloseCommandAndEvent()
        {
            RunInSta(() =>
            {
                var tabControl = new FacetTabControl();
                bool customCommandExecuted = false;
                bool closedEventRaised = false;

                var customCloseCommand = new RelayCommandTest(_ => customCommandExecuted = true);

                var page = new FacetTabPage
                {
                    Header = "Terminal",
                    IsClosable = true,
                    CloseCommand = customCloseCommand
                };

                page.Closed += (s, e) => closedEventRaised = true;

                tabControl.Items.Add(page);
                Assert.Single(tabControl.Items);

                page.Close();

                Assert.True(customCommandExecuted);
                Assert.True(closedEventRaised);
                Assert.Empty(tabControl.Items);
            });
        }

        [Fact]
        public void Test_FacetTabPage_CloseRequested_Cancellation()
        {
            RunInSta(() =>
            {
                var tabControl = new FacetTabControl();
                bool closedEventRaised = false;

                var page = new FacetTabPage
                {
                    Header = "Unsaved Document",
                    IsClosable = true
                };

                page.CloseRequested += (s, e) =>
                {
                    e.Cancel = true; // cancel closing
                };

                page.Closed += (s, e) => closedEventRaised = true;

                tabControl.Items.Add(page);
                page.Close();

                Assert.False(closedEventRaised);
                Assert.Single(tabControl.Items);
            });
        }

        [Fact]
        public void Test_FacetDatePicker_PropertiesAndTemplate()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var datePicker = new FacetDatePicker
                {
                    Placeholder = "Pick date...",
                    CornerRadius = new CornerRadius(3),
                    SelectedDate = new DateTime(2026, 11, 12)
                };
                datePicker.Resources.MergedDictionaries.Add(themeDict);
                datePicker.Style = (Style)themeDict[typeof(FacetDatePicker)];

                Assert.Equal("Pick date...", datePicker.Placeholder);
                Assert.Equal(new CornerRadius(3), datePicker.CornerRadius);
                Assert.Equal(new DateTime(2026, 11, 12), datePicker.SelectedDate);

                datePicker.ApplyTemplate();
                datePicker.Measure(new Size(200, 32));
                datePicker.Arrange(new Rect(0, 0, 200, 32));
                datePicker.UpdateLayout();

                Assert.True(datePicker.DesiredSize.Width > 0);
                Assert.True(datePicker.DesiredSize.Height > 0);
            });
        }

        [Fact]
        public void Test_Calendar_StylingAndSelection()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var calendar = new Calendar
                {
                    SelectedDate = new DateTime(2026, 11, 12)
                };
                calendar.Resources.MergedDictionaries.Add(themeDict);
                calendar.Style = (Style)themeDict[typeof(Calendar)];

                Assert.Equal(new DateTime(2026, 11, 12), calendar.SelectedDate);

                calendar.ApplyTemplate();
                calendar.Measure(new Size(220, 220));
                calendar.Arrange(new Rect(0, 0, 220, 220));
                calendar.UpdateLayout();

                Assert.True(calendar.DesiredSize.Width > 0);
            });
        }

        [Fact]
        public void Test_FacetColorPicker_RgbAndHexSync()
        {
            RunInSta(() =>
            {
                var colorPicker = new FacetColorPicker();

                // Initial default check (Cyan #0EA5E9)
                Assert.Equal(Color.FromRgb(14, 165, 233), colorPicker.SelectedColor);
                Assert.Equal("#0EA5E9", colorPicker.HexCode);
                Assert.Equal(14, colorPicker.R);
                Assert.Equal(165, colorPicker.G);
                Assert.Equal(233, colorPicker.B);
                Assert.Equal(255, colorPicker.A);

                // Change via SelectedColor
                colorPicker.SelectedColor = Color.FromArgb(255, 244, 63, 94); // Rose
                Assert.Equal("#F43F5E", colorPicker.HexCode);
                Assert.Equal(244, colorPicker.R);
                Assert.Equal(63, colorPicker.G);
                Assert.Equal(94, colorPicker.B);

                // Change via HexCode
                colorPicker.HexCode = "#10B981"; // Emerald
                Assert.Equal(Color.FromRgb(16, 185, 129), colorPicker.SelectedColor);
                Assert.Equal(16, colorPicker.R);
                Assert.Equal(185, colorPicker.G);
                Assert.Equal(129, colorPicker.B);

                // Change via RGB
                colorPicker.R = 139;
                colorPicker.G = 92;
                colorPicker.B = 246; // Violet
                Assert.Equal(Color.FromRgb(139, 92, 246), colorPicker.SelectedColor);
                Assert.Equal("#8B5CF6", colorPicker.HexCode);
            });
        }

        [Fact]
        public void Test_FacetColorPicker_PaletteSelectionAndModes()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var colorPicker = new FacetColorPicker
                {
                    DisplayMode = FacetColorPickerMode.Inline
                };
                colorPicker.Resources.MergedDictionaries.Add(themeDict);
                colorPicker.Style = (Style)themeDict[typeof(FacetColorPicker)];

                Assert.NotNull(colorPicker.PaletteColors);
                Assert.NotEmpty(colorPicker.PaletteColors);

                // Select from Palette via Command
                var targetColor = Color.FromRgb(245, 158, 11); // Amber
                Assert.True(colorPicker.SelectColorCommand.CanExecute(targetColor));
                colorPicker.SelectColorCommand.Execute(targetColor);

                Assert.Equal(targetColor, colorPicker.SelectedColor);
                Assert.Equal("#F59E0B", colorPicker.HexCode);

                colorPicker.ApplyTemplate();
                colorPicker.Measure(new Size(280, 400));
                colorPicker.Arrange(new Rect(0, 0, 280, 400));
                colorPicker.UpdateLayout();

                Assert.True(colorPicker.DesiredSize.Width > 0);
            });
        }

        [Fact]
        public void Test_EmailClient_ViewModel_And_View_Functionality()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                // 1. Test ViewModel logic
                var vm = new Facet.Ui.Wpf.Demo.ViewModels.EmailClientViewModel();
                Assert.NotEmpty(vm.Folders);
                Assert.NotEmpty(vm.AllEmails);
                Assert.NotEmpty(vm.FilteredEmails);
                Assert.NotNull(vm.SelectedEmail);
                Assert.True(vm.HasSelectedEmail);

                // Filter by unread
                vm.SelectedFilter = "Unread";
                Assert.All(vm.FilteredEmails, e => Assert.True(e.IsUnread));

                // Filter by search query
                vm.SelectedFilter = "All";
                vm.SearchQuery = "Sarah";
                Assert.Single(vm.FilteredEmails);
                Assert.Contains("Sarah Jenkins", vm.FilteredEmails[0].SenderName);

                // Star toggle
                var targetEmail = vm.FilteredEmails[0];
                bool initialStar = targetEmail.IsStarred;
                vm.ToggleStarCommand.Execute(targetEmail);
                Assert.Equal(!initialStar, targetEmail.IsStarred);

                // Send reply
                vm.SelectedEmail = targetEmail;
                vm.ReplyText = "Thanks Sarah! The architecture proposal looks great.";
                int countBefore = vm.AllEmails.Count;
                vm.SendReplyCommand.Execute(null);
                Assert.Equal(countBefore + 1, vm.AllEmails.Count);
                Assert.Empty(vm.ReplyText);
                Assert.True(vm.IsStatusBannerVisible);

                // Folder selection (Drafts)
                vm.SearchQuery = string.Empty;
                vm.SelectFolderCommand.Execute("Drafts");
                Assert.Equal("Drafts", vm.SelectedFolder?.Name);
                Assert.NotEmpty(vm.FilteredEmails);
                Assert.All(vm.FilteredEmails, e => Assert.Equal("Drafts", e.Folder));

                // Folder selection (Sent)
                vm.SelectFolderCommand.Execute("Sent");
                Assert.Equal("Sent", vm.SelectedFolder?.Name);
                Assert.NotEmpty(vm.FilteredEmails);

                // Mark all read
                vm.SelectFolderCommand.Execute("Inbox");
                vm.MarkAllReadCommand.Execute(null);
                Assert.All(vm.FilteredEmails, e => Assert.False(e.IsUnread));

                // Archive email
                var emailToArchive = vm.FilteredEmails.First();
                vm.ArchiveCommand.Execute(emailToArchive);
                Assert.Equal("Archive", emailToArchive.Folder);

                // Delete email to trash
                var emailToDelete = vm.FilteredEmails.First();
                vm.DeleteCommand.Execute(emailToDelete);
                Assert.Equal("Trash", emailToDelete.Folder);

                // 2. Test View layout and tree
                var view = new EmailClientView
                {
                    DataContext = vm
                };
                view.Resources.MergedDictionaries.Add(themeDict);
                view.Measure(new Size(1200, 800));
                view.Arrange(new Rect(0, 0, 1200, 800));
                view.UpdateLayout();

                Assert.True(view.DesiredSize.Width > 0);
                Assert.True(view.DesiredSize.Height > 0);

                var searchBox = FindVisualChild<FacetSearchBox>(view);
                Assert.NotNull(searchBox);

                var cards = new List<FacetCard>();
                void CollectCards(DependencyObject parent)
                {
                    int count = VisualTreeHelper.GetChildrenCount(parent);
                    for (int i = 0; i < count; i++)
                    {
                        var child = VisualTreeHelper.GetChild(parent, i);
                        if (child is FacetCard c) cards.Add(c);
                        CollectCards(child);
                    }
                }
                CollectCards(view);
                Assert.NotEmpty(cards);
            });
        }

        [Fact]
        public void Test_FacetButtonGroup_Defaults_And_CustomProperties()
        {
            RunInSta(() =>
            {
                var group = new FacetButtonGroup();
                Assert.Equal(Orientation.Horizontal, group.Orientation);
                Assert.Equal(new CornerRadius(2), group.CornerRadius);
                Assert.Equal(FacetButtonGroupSize.Default, group.Size);

                group.Orientation = Orientation.Vertical;
                group.CornerRadius = new CornerRadius(4);
                group.Size = FacetButtonGroupSize.Large;

                Assert.Equal(Orientation.Vertical, group.Orientation);
                Assert.Equal(new CornerRadius(4), group.CornerRadius);
                Assert.Equal(FacetButtonGroupSize.Large, group.Size);

                var dummyButton = new Button();
                FacetButtonGroup.SetCornerRadius(dummyButton, new CornerRadius(3));
                FacetButtonGroup.SetPosition(dummyButton, FacetButtonGroupPosition.First);
                FacetButtonGroup.SetSize(dummyButton, FacetButtonGroupSize.Small);

                Assert.Equal(new CornerRadius(3), FacetButtonGroup.GetCornerRadius(dummyButton));
                Assert.Equal(FacetButtonGroupPosition.First, FacetButtonGroup.GetPosition(dummyButton));
                Assert.Equal(FacetButtonGroupSize.Small, FacetButtonGroup.GetSize(dummyButton));
            });
        }

        [Fact]
        public void Test_FacetButtonGroup_Horizontal_PositionAndCornerRadiusAndMargins()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var group = new FacetButtonGroup
                {
                    Orientation = Orientation.Horizontal,
                    CornerRadius = new CornerRadius(4)
                };
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(FacetButtonGroup)];

                var btn1 = new Button { Content = "First" };
                var btn2 = new Button { Content = "Middle" };
                var btn3 = new Button { Content = "Last" };

                group.Items.Add(btn1);
                group.Items.Add(btn2);
                group.Items.Add(btn3);

                group.ApplyTemplate();
                group.Measure(new Size(500, 100));
                group.Arrange(new Rect(0, 0, 500, 100));
                group.UpdateLayout();

                // Button 1 (First)
                Assert.Equal(FacetButtonGroupPosition.First, FacetButtonGroup.GetPosition(btn1));
                Assert.Equal(new CornerRadius(4, 0, 0, 4), FacetButtonGroup.GetCornerRadius(btn1));
                Assert.Equal(new Thickness(0), btn1.Margin);

                // Button 2 (Middle)
                Assert.Equal(FacetButtonGroupPosition.Middle, FacetButtonGroup.GetPosition(btn2));
                Assert.Equal(new CornerRadius(0), FacetButtonGroup.GetCornerRadius(btn2));
                Assert.Equal(new Thickness(-1, 0, 0, 0), btn2.Margin);

                // Button 3 (Last)
                Assert.Equal(FacetButtonGroupPosition.Last, FacetButtonGroup.GetPosition(btn3));
                Assert.Equal(new CornerRadius(0, 4, 4, 0), FacetButtonGroup.GetCornerRadius(btn3));
                Assert.Equal(new Thickness(-1, 0, 0, 0), btn3.Margin);
            });
        }

        [Fact]
        public void Test_FacetButtonGroup_Vertical_PositionAndCornerRadiusAndMargins()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var group = new FacetButtonGroup
                {
                    Orientation = Orientation.Vertical,
                    CornerRadius = new CornerRadius(4)
                };
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(FacetButtonGroup)];

                var btn1 = new Button { Content = "Top" };
                var btn2 = new Button { Content = "Center" };
                var btn3 = new Button { Content = "Bottom" };

                group.Items.Add(btn1);
                group.Items.Add(btn2);
                group.Items.Add(btn3);

                group.ApplyTemplate();
                group.Measure(new Size(200, 300));
                group.Arrange(new Rect(0, 0, 200, 300));
                group.UpdateLayout();

                // Button 1 (First/Top)
                Assert.Equal(FacetButtonGroupPosition.First, FacetButtonGroup.GetPosition(btn1));
                Assert.Equal(new CornerRadius(4, 4, 0, 0), FacetButtonGroup.GetCornerRadius(btn1));
                Assert.Equal(new Thickness(0), btn1.Margin);

                // Button 2 (Middle/Center)
                Assert.Equal(FacetButtonGroupPosition.Middle, FacetButtonGroup.GetPosition(btn2));
                Assert.Equal(new CornerRadius(0), FacetButtonGroup.GetCornerRadius(btn2));
                Assert.Equal(new Thickness(0, -1, 0, 0), btn2.Margin);

                // Button 3 (Last/Bottom)
                Assert.Equal(FacetButtonGroupPosition.Last, FacetButtonGroup.GetPosition(btn3));
                Assert.Equal(new CornerRadius(0, 0, 4, 4), FacetButtonGroup.GetCornerRadius(btn3));
                Assert.Equal(new Thickness(0, -1, 0, 0), btn3.Margin);
            });
        }

        [Fact]
        public void Test_FacetButtonGroup_Single_Item()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var group = new FacetButtonGroup
                {
                    CornerRadius = new CornerRadius(3)
                };
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(FacetButtonGroup)];

                var btn = new Button { Content = "Solo" };
                group.Items.Add(btn);

                group.ApplyTemplate();
                group.Measure(new Size(200, 50));
                group.Arrange(new Rect(0, 0, 200, 50));
                group.UpdateLayout();

                Assert.Equal(FacetButtonGroupPosition.Single, FacetButtonGroup.GetPosition(btn));
                Assert.Equal(new CornerRadius(3, 3, 3, 3), FacetButtonGroup.GetCornerRadius(btn));
                Assert.Equal(new Thickness(0), btn.Margin);
            });
        }

        [Fact]
        public void Test_FacetButtonGroup_Sizing_Variants()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                // Small
                var groupSmall = new FacetButtonGroup { Size = FacetButtonGroupSize.Small };
                groupSmall.Resources.MergedDictionaries.Add(themeDict);
                groupSmall.Style = (Style)themeDict[typeof(FacetButtonGroup)];
                var btnSmall = new Button { Content = "Small" };
                groupSmall.Items.Add(btnSmall);
                groupSmall.ApplyTemplate();
                groupSmall.Measure(new Size(200, 50));
                groupSmall.Arrange(new Rect(0, 0, 200, 50));
                groupSmall.UpdateLayout();
                Assert.Equal(24.0, btnSmall.Height);

                // Large
                var groupLarge = new FacetButtonGroup { Size = FacetButtonGroupSize.Large };
                groupLarge.Resources.MergedDictionaries.Add(themeDict);
                groupLarge.Style = (Style)themeDict[typeof(FacetButtonGroup)];
                var btnLarge = new Button { Content = "Large" };
                groupLarge.Items.Add(btnLarge);
                groupLarge.ApplyTemplate();
                groupLarge.Measure(new Size(200, 50));
                groupLarge.Arrange(new Rect(0, 0, 200, 50));
                groupLarge.UpdateLayout();
                Assert.Equal(36.0, btnLarge.Height);
            });
        }

        [Fact]
        public void Test_FacetButtonGroup_ToggleAndRadioButtonStyles()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var group = new FacetButtonGroup();
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(FacetButtonGroup)];

                var toggle = new ToggleButton
                {
                    Content = "Bold",
                    IsChecked = true,
                    Style = (Style)themeDict["Facet.Wpf.Ui.Style.ToggleButton.Button"]
                };
                var radio = new RadioButton
                {
                    Content = "Option 1",
                    IsChecked = false,
                    Style = (Style)themeDict["Facet.Wpf.Ui.Style.RadioButton.Button"]
                };

                group.Items.Add(toggle);
                group.Items.Add(radio);

                group.ApplyTemplate();
                group.Measure(new Size(300, 50));
                group.Arrange(new Rect(0, 0, 300, 50));
                group.UpdateLayout();

                Assert.Equal(FacetButtonGroupPosition.First, FacetButtonGroup.GetPosition(toggle));
                Assert.Equal(FacetButtonGroupPosition.Last, FacetButtonGroup.GetPosition(radio));
                Assert.True(toggle.IsChecked);
                Assert.False(radio.IsChecked);
            });
        }

        [Fact]
        public void Test_FacetButtonGroup_ItemsSource_Support()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var group = new FacetButtonGroup
                {
                    ItemsSource = new[] { "Action 1", "Action 2", "Action 3" }
                };
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(FacetButtonGroup)];

                group.ApplyTemplate();
                group.Measure(new Size(400, 50));
                group.Arrange(new Rect(0, 0, 400, 50));
                group.UpdateLayout();

                Assert.Equal(3, group.Items.Count);
            });
        }

        [Fact]
        public void Test_FacetButtonGroup_With_TextBoxes_Horizontal_PositionCornerRadiusAndMargins()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var group = new FacetButtonGroup
                {
                    Orientation = Orientation.Horizontal,
                    CornerRadius = new CornerRadius(4)
                };
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(FacetButtonGroup)];

                var btnPrepend = new Button { Content = "-" };
                btnPrepend.Style = (Style)themeDict[typeof(Button)];
                var txtInput = new TextBox { Text = "100", Width = 80 };
                txtInput.Style = (Style)themeDict[typeof(TextBox)];
                var btnAppend = new Button { Content = "+" };
                btnAppend.Style = (Style)themeDict[typeof(Button)];

                group.Items.Add(btnPrepend);
                group.Items.Add(txtInput);
                group.Items.Add(btnAppend);

                group.ApplyTemplate();
                group.Measure(new Size(500, 100));
                group.Arrange(new Rect(0, 0, 500, 100));
                group.UpdateLayout();

                // Button Prepend (First)
                Assert.Equal(FacetButtonGroupPosition.First, FacetButtonGroup.GetPosition(btnPrepend));
                Assert.Equal(new CornerRadius(4, 0, 0, 4), FacetButtonGroup.GetCornerRadius(btnPrepend));
                Assert.Equal(new Thickness(0), btnPrepend.Margin);

                // TextBox (Middle)
                Assert.Equal(FacetButtonGroupPosition.Middle, FacetButtonGroup.GetPosition(txtInput));
                Assert.Equal(new CornerRadius(0), FacetButtonGroup.GetCornerRadius(txtInput));
                Assert.Equal(new Thickness(-1, 0, 0, 0), txtInput.Margin);

                // Button Append (Last)
                Assert.Equal(FacetButtonGroupPosition.Last, FacetButtonGroup.GetPosition(btnAppend));
                Assert.Equal(new CornerRadius(0, 4, 4, 0), FacetButtonGroup.GetCornerRadius(btnAppend));
                Assert.Equal(new Thickness(-1, 0, 0, 0), btnAppend.Margin);

                // Check internal Border CornerRadius of TextBox template
                txtInput.ApplyTemplate();
                var border = FindVisualChild<Border>(txtInput);
                Assert.NotNull(border);
                Assert.Equal(new CornerRadius(0), border.CornerRadius);
            });
        }

        [Fact]
        public void Test_FacetButtonGroup_With_TextBoxes_SizingVariants()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                // Small
                var groupSmall = new FacetButtonGroup { Size = FacetButtonGroupSize.Small };
                groupSmall.Resources.MergedDictionaries.Add(themeDict);
                groupSmall.Style = (Style)themeDict[typeof(FacetButtonGroup)];
                var txtSmall = new TextBox { Text = "Small" };
                txtSmall.Style = (Style)themeDict[typeof(TextBox)];
                groupSmall.Items.Add(txtSmall);
                groupSmall.ApplyTemplate();
                groupSmall.Measure(new Size(200, 50));
                groupSmall.Arrange(new Rect(0, 0, 200, 50));
                groupSmall.UpdateLayout();

                Assert.Equal(24.0, txtSmall.Height);
                Assert.Equal(new Thickness(5, 1, 5, 1), txtSmall.Padding);

                // Large
                var groupLarge = new FacetButtonGroup { Size = FacetButtonGroupSize.Large };
                groupLarge.Resources.MergedDictionaries.Add(themeDict);
                groupLarge.Style = (Style)themeDict[typeof(FacetButtonGroup)];
                var txtLarge = new TextBox { Text = "Large" };
                txtLarge.Style = (Style)themeDict[typeof(TextBox)];
                groupLarge.Items.Add(txtLarge);
                groupLarge.ApplyTemplate();
                groupLarge.Measure(new Size(200, 50));
                groupLarge.Arrange(new Rect(0, 0, 200, 50));
                groupLarge.UpdateLayout();

                Assert.Equal(36.0, txtLarge.Height);
                Assert.Equal(new Thickness(8, 5, 8, 5), txtLarge.Padding);
            });
        }

        [Fact]
        public void Test_FacetButtonGroup_With_SearchBox_And_PasswordBox()
        {
            RunInSta(() =>
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/FacetTheme.xaml", UriKind.Absolute)
                };

                var group = new FacetButtonGroup
                {
                    CornerRadius = new CornerRadius(3)
                };
                group.Resources.MergedDictionaries.Add(themeDict);
                group.Style = (Style)themeDict[typeof(FacetButtonGroup)];

                var searchBox = new FacetSearchBox { Placeholder = "Search..." };
                searchBox.Style = (Style)themeDict[typeof(FacetSearchBox)];
                var btn = new Button { Content = "Go" };
                btn.Style = (Style)themeDict[typeof(Button)];

                group.Items.Add(searchBox);
                group.Items.Add(btn);

                group.ApplyTemplate();
                group.Measure(new Size(400, 50));
                group.Arrange(new Rect(0, 0, 400, 50));
                group.UpdateLayout();

                Assert.Equal(FacetButtonGroupPosition.First, FacetButtonGroup.GetPosition(searchBox));
                Assert.Equal(new CornerRadius(3, 0, 0, 3), FacetButtonGroup.GetCornerRadius(searchBox));

                searchBox.ApplyTemplate();
                var searchBorder = FindVisualChild<Border>(searchBox);
                Assert.NotNull(searchBorder);
                Assert.Equal(new CornerRadius(3, 0, 0, 3), searchBorder.CornerRadius);

                Assert.Equal(FacetButtonGroupPosition.Last, FacetButtonGroup.GetPosition(btn));
                Assert.Equal(new CornerRadius(0, 3, 3, 0), FacetButtonGroup.GetCornerRadius(btn));
            });
        }

        [Fact]
        public void Test_FacetNumericUpDown_Properties_And_Commands()
        {
            RunInSta(() =>
            {
                var num = new FacetNumericUpDown
                {
                    Minimum = 0,
                    Maximum = 100,
                    SmallChange = 5,
                    DecimalPlaces = 2,
                    Unit = "px",
                    Value = 50
                };

                num.ApplyTemplate();
                num.Measure(new Size(120, 30));
                num.Arrange(new Rect(0, 0, 120, 30));
                num.UpdateLayout();

                Assert.Equal(50.0, num.Value);
                Assert.Equal(0.0, num.Minimum);
                Assert.Equal(100.0, num.Maximum);
                Assert.Equal("px", num.Unit);
                Assert.Equal(2, num.DecimalPlaces);

                // Step up
                Assert.True(num.CanStepUp());
                num.StepUp();
                Assert.Equal(55.0, num.Value);

                // Step down
                Assert.True(num.CanStepDown());
                num.StepDown();
                Assert.Equal(50.0, num.Value);

                // Minimum and Maximum clamping
                num.Value = 150;
                Assert.Equal(100.0, num.Value);
                Assert.False(num.CanStepUp());

                num.Value = -20;
                Assert.Equal(0.0, num.Value);
                Assert.False(num.CanStepDown());

                // Value changed event
                double eventNewVal = 0;
                num.ValueChanged += (s, e) => { eventNewVal = e.NewValue; };
                num.Value = 25;
                Assert.Equal(25.0, eventNewVal);

                // Commands
                Assert.NotNull(num.UpCommand);
                Assert.NotNull(num.DownCommand);
                Assert.True(num.UpCommand.CanExecute(null));
                num.UpCommand.Execute(null);
                Assert.Equal(30.0, num.Value);
            });
        }

        [Fact]
        public void Test_FacetLogViewer_Functionality_And_Filtering()
        {
            RunInSta(() =>
            {
                var viewer = new FacetLogViewer();
                viewer.ApplyTemplate();

                // Add logs
                viewer.AddLog("System initialized", FacetLogLevel.Info, "Core");
                viewer.AddLog("Connecting to database...", FacetLogLevel.Debug, "Database");
                viewer.AddLog("Disk space low", FacetLogLevel.Warning, "Storage");
                viewer.AddLog("Failed to fetch node", FacetLogLevel.Error, "Network", "Connection timed out");

                Assert.NotNull(viewer.FilteredItemsSource);
                var items = viewer.FilteredItemsSource.Cast<FacetLogEntry>().ToList();
                Assert.Equal(4, items.Count);

                // Test min level filter
                viewer.MinLevel = FacetLogLevel.Warning;
                items = viewer.FilteredItemsSource.Cast<FacetLogEntry>().ToList();
                Assert.Equal(2, items.Count);

                // Test text filter
                viewer.MinLevel = FacetLogLevel.Trace;
                viewer.FilterText = "Database";
                items = viewer.FilteredItemsSource.Cast<FacetLogEntry>().ToList();
                Assert.Single(items);
                Assert.Equal("Connecting to database...", items[0].Message);

                // Test clear
                viewer.FilterText = string.Empty;
                viewer.Clear();
                items = viewer.FilteredItemsSource.Cast<FacetLogEntry>().ToList();
                Assert.Empty(items);
            });
        }

        [Fact]
        public void Test_FacetSparkline_Rendering_And_Properties()
        {
            RunInSta(() =>
            {
                var data = new List<double> { 10, 25, 18, 40, 32, 55, 48, 70 };
                var sparkline = new FacetSparkline
                {
                    Values = data,
                    Type = SparklineType.Line,
                    StrokeThickness = 2.0,
                    ShowDots = true,
                    HighlightLastPoint = true
                };

                sparkline.Measure(new Size(100, 30));
                sparkline.Arrange(new Rect(0, 0, 100, 30));
                sparkline.UpdateLayout();

                Assert.Equal(SparklineType.Line, sparkline.Type);
                Assert.Equal(8, sparkline.Values.Count());

                // Area sparkline
                sparkline.Type = SparklineType.Area;
                sparkline.Measure(new Size(100, 30));
                sparkline.Arrange(new Rect(0, 0, 100, 30));
                sparkline.UpdateLayout();
                Assert.Equal(SparklineType.Area, sparkline.Type);

                // Bar sparkline
                sparkline.Type = SparklineType.Bar;
                sparkline.Measure(new Size(100, 30));
                sparkline.Arrange(new Rect(0, 0, 100, 30));
                sparkline.UpdateLayout();
                Assert.Equal(SparklineType.Bar, sparkline.Type);
            });
        }

        [Fact]
        public void Test_FacetCommandPalette_Filtering_And_Execution()
        {
            RunInSta(() =>
            {
                var palette = new FacetCommandPalette();
                palette.ApplyTemplate();

                bool executedAction = false;
                palette.AddCommand("Open Dashboard", () => { executedAction = true; }, "Navigation", "Ctrl+D");
                palette.AddCommand("Run Diagnostics", () => { }, "Tools", "F5");
                palette.AddCommand("Export Metrics", () => { }, "File", "Ctrl+E");

                Assert.NotNull(palette.FilteredItems);
                var items = palette.FilteredItems.Cast<FacetCommandItem>().ToList();
                Assert.Equal(3, items.Count);

                // Filter by title / shortcut
                palette.SearchText = "Dashboard";
                items = palette.FilteredItems.Cast<FacetCommandItem>().ToList();
                Assert.Single(items);
                Assert.Equal("Open Dashboard", items[0].Title);

                // Open palette and execute item
                palette.Show();
                Assert.True(palette.IsOpen);

                palette.ExecuteItem(items[0]);
                Assert.True(executedAction);
                Assert.False(palette.IsOpen); // Closed on execute
            });
        }

        [Fact]
        public void Test_SystemColorsOverrides_LoadedFromColorsXaml()
        {
            RunInSta(() =>
            {
                var dict = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Facet.Ui.Wpf;component/Themes/Colors.xaml", UriKind.Absolute)
                };

                Assert.True(dict.Contains(SystemColors.WindowBrushKey));
                Assert.True(dict.Contains(SystemColors.WindowTextBrushKey));
                Assert.True(dict.Contains(SystemColors.ControlBrushKey));
                Assert.True(dict.Contains(SystemColors.ControlTextBrushKey));
                Assert.True(dict.Contains(SystemColors.HighlightBrushKey));
                Assert.True(dict.Contains(SystemColors.HighlightTextBrushKey));
                Assert.True(dict.Contains(SystemColors.MenuBrushKey));
                Assert.True(dict.Contains(SystemColors.MenuTextBrushKey));
                Assert.True(dict.Contains(SystemColors.MenuBarBrushKey));

                var windowBrush = dict[SystemColors.WindowBrushKey] as SolidColorBrush;
                Assert.NotNull(windowBrush);
                Assert.Equal(0x18, windowBrush.Color.R);
                Assert.Equal(0x18, windowBrush.Color.G);
                Assert.Equal(0x1B, windowBrush.Color.B);

                var windowTextBrush = dict[SystemColors.WindowTextBrushKey] as SolidColorBrush;
                Assert.NotNull(windowTextBrush);
                Assert.Equal(0xE4, windowTextBrush.Color.R);
                Assert.Equal(0xE4, windowTextBrush.Color.G);
                Assert.Equal(0xE7, windowTextBrush.Color.B);
            });
        }

        [Fact]
        public void Test_ContainerStyles_Window_UserControl_Page()
        {
            RunInSta(() =>
            {
                var windowStyle = Application.Current.TryFindResource("Facet.Wpf.Ui.Style.Window") as Style;
                Assert.NotNull(windowStyle);
                Assert.Equal(typeof(Window), windowStyle.TargetType);

                var userControlStyle = Application.Current.TryFindResource("Facet.Wpf.Ui.Style.UserControl") as Style;
                Assert.NotNull(userControlStyle);
                Assert.Equal(typeof(UserControl), userControlStyle.TargetType);

                var pageStyle = Application.Current.TryFindResource("Facet.Wpf.Ui.Style.Page") as Style;
                Assert.NotNull(pageStyle);
                Assert.Equal(typeof(Page), pageStyle.TargetType);

                var implicitUcStyle = Application.Current.TryFindResource(typeof(UserControl)) as Style;
                Assert.NotNull(implicitUcStyle);

                var implicitPageStyle = Application.Current.TryFindResource(typeof(Page)) as Style;
                Assert.NotNull(implicitPageStyle);

                var implicitWindowStyle = Application.Current.TryFindResource(typeof(Window)) as Style;
                Assert.NotNull(implicitWindowStyle);

                // Verify styles apply properly when assigned or resolved
                var uc = new UserControl { Style = implicitUcStyle };
                Assert.NotNull(uc.Style);
                Assert.NotNull(uc.Background);
                var ucBg = uc.Background as SolidColorBrush;
                Assert.NotNull(ucBg);
                Assert.Equal(0x18, ucBg.Color.R);
                Assert.Equal(0x18, ucBg.Color.G);
                Assert.Equal(0x1B, ucBg.Color.B);

                var page = new Page { Style = implicitPageStyle };
                Assert.NotNull(page.Style);
                Assert.NotNull(page.Background);
                var pageBg = page.Background as SolidColorBrush;
                Assert.NotNull(pageBg);
                Assert.Equal(0x18, pageBg.Color.R);
                Assert.Equal(0x18, pageBg.Color.G);
                Assert.Equal(0x1B, pageBg.Color.B);
            });
        }

        private class RelayCommandTest : System.Windows.Input.ICommand
        {
            private readonly Action<object?> _execute;
            public RelayCommandTest(Action<object?> execute) => _execute = execute;
            public bool CanExecute(object? parameter) => true;
            public void Execute(object? parameter) => _execute(parameter);
            public event EventHandler? CanExecuteChanged { add { } remove { } }
        }

        private static void DumpVisualTree(DependencyObject parent, int indent)
        {
            if (parent == null) return;
            string pad = new string(' ', indent * 2);
            System.Console.WriteLine($"[DEBUG_LOG] {pad}{parent.GetType().Name}");
            int count = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < count; i++)
            {
                DumpVisualTree(VisualTreeHelper.GetChild(parent, i), indent + 1);
            }
        }

        private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;
            int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childrenCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T typedChild)
                    return typedChild;

                var result = FindVisualChild<T>(child);
                if (result != null)
                    return result;
            }
            return null;
        }
    }
}
