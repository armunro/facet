using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

using Facet.Ui.Wpf.Controls;
using Facet.Ui.Wpf.Demo.ViewModels;

namespace Facet.Ui.Wpf.Demo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : FacetWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            PreviewKeyDown += OnMainWindowPreviewKeyDown;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                var iconNav = TryFindResource("Facet.Wpf.Ui.Icon.Geometry.Navigation") as Geometry;
                var iconDash = TryFindResource("Facet.Wpf.Ui.Icon.Geometry.Dashboard") as Geometry;
                var iconCtrl = TryFindResource("Facet.Wpf.Ui.Icon.Geometry.Controls") as Geometry;
                var iconTable = TryFindResource("Facet.Wpf.Ui.Icon.Geometry.Table") as Geometry;
                var iconMail = TryFindResource("Facet.Wpf.Ui.Icon.Geometry.Mail") as Geometry;
                var iconPalette = TryFindResource("Facet.Wpf.Ui.Icon.Geometry.Palette") as Geometry;
                var iconLayers = TryFindResource("Facet.Wpf.Ui.Icon.Geometry.Layers") as Geometry;
                var iconRef = TryFindResource("Facet.Wpf.Ui.Icon.Geometry.Refresh") as Geometry;

                MainCommandPalette.AddCommand("Go to Dashboard", () => vm.SelectedSection = "Dashboard", "Navigation", "Ctrl+1", iconDash);
                MainCommandPalette.AddCommand("Go to Buttons & Actions", () => vm.SelectedSection = "Buttons", "Navigation", "Ctrl+2", iconCtrl);
                MainCommandPalette.AddCommand("Go to Form Inputs & Steppers", () => vm.SelectedSection = "Inputs", "Navigation", "Ctrl+3", iconCtrl);
                MainCommandPalette.AddCommand("Go to Data Tables & Trees", () => vm.SelectedSection = "DataTables", "Navigation", "Ctrl+4", iconTable);
                MainCommandPalette.AddCommand("Go to Navigation Demo", () => vm.SelectedSection = "NavigationDemo", "Navigation", "Ctrl+5", iconNav);
                MainCommandPalette.AddCommand("Go to Cards & Containers", () => vm.SelectedSection = "CardsContainers", "Navigation", "Ctrl+6", iconLayers);
                MainCommandPalette.AddCommand("Go to Design System & Colors", () => vm.SelectedSection = "DesignSystem", "Navigation", "Ctrl+7", iconPalette);
                MainCommandPalette.AddCommand("Go to Email Client Showcase", () => vm.SelectedSection = "EmailClient", "Navigation", "Ctrl+8", iconMail);

                MainCommandPalette.AddCommand("Toggle Sidebar Expanded / Compact", () => vm.ToggleSidebarCommand.Execute(null), "View", "Ctrl+B");
                MainCommandPalette.AddCommand("Refresh Telemetry Data", () => vm.RefreshDataCommand.Execute(null), "Actions", "F5", iconRef);
            }
        }

        private void OnMainWindowPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                if (e.Key == Key.P || e.Key == Key.K)
                {
                    if (DataContext is MainViewModel vm)
                    {
                        vm.IsCommandPaletteOpen = !vm.IsCommandPaletteOpen;
                        e.Handled = true;
                    }
                }
            }
        }
    }
}