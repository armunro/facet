# CLAUDE.md — Vellum UI Developer Guide

This repository / project uses **Vellum UI** (`ARmunro.VellumUI`), a high-density dark slate WPF UI framework for technical applications.

## Key Design System Principles
- **Theme**: High-density engineering aesthetic, minimal 0–1px border radius, compact padding/margins.
- **Backgrounds**: Canvas `#090D16` (`Vellum.Brush.Background.Canvas`), Surface `#0F172A` (`Vellum.Brush.Background.Surface`), Elevated `#1E293B` (`Vellum.Brush.Background.Elevated`).
- **Accents**: Primary Cyan `#0EA5E9` (`Vellum.Brush.Primary`), Secondary Violet `#8B5CF6` (`Vellum.Brush.Secondary`).
- **Typography**: Primary `#F8FAFC`, Secondary `#94A3B8`, Muted `#64748B`.

---

## Theme Setup
Ensure theme dictionary is merged in `App.xaml`:
```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

---

## XAML Namespace
```xml
xmlns:vellum="clr-namespace:VellumUI.Controls;assembly=VellumUI"
```

---

## Common Controls & Usage Patterns

### 1. Main Window with Top & Side Navigation
```xml
<vellum:VellumWindow x:Class="MyApp.MainWindow"
                    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:vellum="clr-namespace:VellumUI.Controls;assembly=VellumUI"
                    Title="Vellum App"
                    WindowIcon="{StaticResource Vellum.Icon.Geometry.Layers}"
                    Width="1200" Height="800">
    <vellum:VellumWindow.TitleBarContent>
        <vellum:VellumTopMenu>
            <vellum:VellumTopMenuItem Header="File" />
            <vellum:VellumTopMenuItem Header="View" />
        </vellum:VellumTopMenu>
    </vellum:VellumWindow.TitleBarContent>

    <Grid>
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="Auto" />
            <ColumnDefinition Width="*" />
        </Grid.ColumnDefinitions>

        <vellum:VellumLeftNav Grid.Column="0">
            <vellum:VellumNavSection Header="SYSTEM" />
            <vellum:VellumNavItem Header="Overview" Icon="{StaticResource Vellum.Icon.Geometry.Dashboard}" IsSelected="True" />
            <vellum:VellumNavItem Header="Telemetry" Icon="{StaticResource Vellum.Icon.Geometry.Table}" />
            <vellum:VellumNavItem Header="Settings" Icon="{StaticResource Vellum.Icon.Geometry.Settings}" />
        </vellum:VellumLeftNav>

        <Border Grid.Column="1" Background="{StaticResource Vellum.Brush.Background.Canvas}" Padding="8">
            <!-- Content -->
        </Border>
    </Grid>
</vellum:VellumWindow>
```

### 2. Cards & Stat Cards
```xml
<!-- Section Card -->
<vellum:VellumCard Header="METRICS" ShowTopAccent="True" HighlightBrush="{StaticResource Vellum.Brush.Primary}">
    <StackPanel>
        <!-- Child Controls -->
    </StackPanel>
</vellum:VellumCard>

<!-- KPI Card -->
<vellum:VellumStatCard Header="THROUGHPUT"
                      Value="4.8 GB/s"
                      SubText="+8% past hour"
                      Trend="Up"
                      Icon="{StaticResource Vellum.Icon.Geometry.Dashboard}"
                      HighlightBrush="{StaticResource Vellum.Brush.Primary}" />
```

### 3. Button Styles
- `Vellum.Style.Button.Primary`
- `Vellum.Style.Button.Secondary`
- `Vellum.Style.Button.Surface`
- `Vellum.Style.Button.Outline`
- `Vellum.Style.Button.Ghost`
- `Vellum.Style.Button.Success`
- `Vellum.Style.Button.Danger`
- `Vellum.Style.Button.Icon`

### 4. Interactive Components
- **Button Group**: `<vellum:VellumButtonGroup> <Button .../> <Button .../> </vellum:VellumButtonGroup>`
- **Search Box**: `<vellum:VellumSearchBox Text="{Binding FilterText}" Placeholder="Search items..." />`
- **Numeric Up/Down**: `<vellum:VellumNumericUpDown Value="{Binding Value}" Minimum="0" Maximum="100" SmallChange="1" Unit="px" />`
- **Toggle Switch**: `<vellum:VellumToggleSwitch IsChecked="{Binding Enabled}" OnText="ON" OffText="OFF" />`
- **Date Picker**: `<vellum:VellumDatePicker SelectedDate="{Binding SelectedDate}" />`
- **Color Picker**: `<vellum:VellumColorPicker SelectedColor="{Binding SelectedColor}" />`
- **Sparkline**: `<vellum:VellumSparkline Values="{Binding Metrics}" Type="Line|Area|Bar" />`
- **Log Viewer**: `<vellum:VellumLogViewer ItemsSource="{Binding Logs}" AutoScroll="True" />`
- **Command Palette**: `<vellum:VellumCommandPalette IsOpen="{Binding IsPaletteOpen, Mode=TwoWay}" />`
- **Badge**: `<vellum:VellumBadge Text="Online" BadgeType="Success" />` (Primary, Secondary, Success, Warning, Danger, Info, Muted, Outline)
- **Status Indicator**: `<vellum:VellumStatusIndicator Status="Online" />` (Online, Offline, Busy, Away, Warning)

### 5. Vector Icon Geometries
StaticResource keys for `Path` data or icon properties:
`Vellum.Icon.Geometry.[Dashboard | Table | Settings | Search | Layers | Terminal | Filter | Refresh | Copy | Check | User | Bell | Sliders | Palette | Calendar]`
