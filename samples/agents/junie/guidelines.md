# Vellum UI Guidelines for JetBrains Junie

Use this guideline when building or modifying WPF user interfaces using the `ARmunro.VellumUI` framework.

## Overview & Design Principles
- **Aesthetic**: High-density, dark slate engineering interface (minimal 0–1px border radius, tight padding/margins, high information density).
- **Primary Accent**: Electric Cyan (`#0EA5E9` / `#38BDF8`).
- **Secondary Accent**: Electric Violet (`#8B5CF6` / `#A78BFA`).
- **Surfaces**: Canvas (`#090D16`), Surface (`#0F172A`), Elevated (`#1E293B`).
- **Text**: Primary (`#F8FAFC`), Secondary (`#94A3B8`), Muted (`#64748B`).

---

## 1. Application Setup (App.xaml)
Always ensure the Vellum UI theme resource dictionary is merged in `App.xaml`:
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

## 2. Namespace Declaration
When using Vellum UI custom controls in XAML:
```xml
xmlns:vellum="clr-namespace:VellumUI.Controls;assembly=VellumUI"
```

---

## 3. Window & Shell Architecture
Prefer `VellumWindow` instead of the standard WPF `Window` for dark title bar and integrated navigation:
```xml
<vellum:VellumWindow x:Class="MyApp.Views.MainWindow"
                    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:vellum="clr-namespace:VellumUI.Controls;assembly=VellumUI"
                    Title="Application Title"
                    WindowIcon="{StaticResource Vellum.Icon.Geometry.Layers}"
                    Width="1200" Height="800">
    <vellum:VellumWindow.TitleBarContent>
        <vellum:VellumTopMenu>
            <vellum:VellumTopMenuItem Header="File">
                <MenuItem Header="Open..." />
                <MenuItem Header="Save" />
                <Separator />
                <MenuItem Header="Exit" />
            </vellum:VellumTopMenuItem>
            <vellum:VellumTopMenuItem Header="View" />
        </vellum:VellumTopMenu>
    </vellum:VellumWindow.TitleBarContent>

    <Grid>
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="Auto" />
            <ColumnDefinition Width="*" />
        </Grid.ColumnDefinitions>

        <!-- Left Navigation -->
        <vellum:VellumLeftNav Grid.Column="0">
            <vellum:VellumNavSection Header="NAVIGATION" />
            <vellum:VellumNavItem Header="Overview" Icon="{StaticResource Vellum.Icon.Geometry.Dashboard}" IsSelected="True" />
            <vellum:VellumNavItem Header="Data" Icon="{StaticResource Vellum.Icon.Geometry.Table}" />
            <vellum:VellumNavItem Header="Settings" Icon="{StaticResource Vellum.Icon.Geometry.Settings}" />
        </vellum:VellumLeftNav>

        <!-- Main Content -->
        <Border Grid.Column="1" Background="{StaticResource Vellum.Brush.Background.Canvas}" Padding="8">
            <!-- Page Content -->
        </Border>
    </Grid>
</vellum:VellumWindow>
```

---

## 4. Cards & Containers
- `vellum:VellumCard`: Main container with optional header and top accent.
  ```xml
  <vellum:VellumCard Header="SECTION TITLE" ShowTopAccent="True" HighlightBrush="{StaticResource Vellum.Brush.Primary}">
      <!-- Content -->
  </vellum:VellumCard>
  ```
- `vellum:VellumStatCard`: Metric summary card with trend indicator.
  ```xml
  <vellum:VellumStatCard Header="ACTIVE NODES"
                        Value="1,429"
                        SubText="+12% from last hour"
                        Trend="Up"
                        Icon="{StaticResource Vellum.Icon.Geometry.Dashboard}"
                        HighlightBrush="{StaticResource Vellum.Brush.Primary}" />
  ```
- `vellum:VellumCallout`: Alert / info notice banner.
  ```xml
  <vellum:VellumCallout Title="System Notice"
                       Message="Update completed successfully."
                       AccentBrush="{StaticResource Vellum.Brush.Success}" />
  ```

---

## 5. Controls & Form Inputs
- **Buttons**:
  - Primary Action: `Style="{StaticResource Vellum.Style.Button.Primary}"`
  - Secondary Action: `Style="{StaticResource Vellum.Style.Button.Secondary}"`
  - Surface/Card Action: `Style="{StaticResource Vellum.Style.Button.Surface}"`
  - Subtle/Bordered: `Style="{StaticResource Vellum.Style.Button.Outline}"`
  - Ghost: `Style="{StaticResource Vellum.Style.Button.Ghost}"`
  - Success: `Style="{StaticResource Vellum.Style.Button.Success}"`
  - Danger/Destructive: `Style="{StaticResource Vellum.Style.Button.Danger}"`
  - Icon Only: `Style="{StaticResource Vellum.Style.Button.Icon}"`
- **Button Group**:
  ```xml
  <vellum:VellumButtonGroup>
      <Button Content="Day" Style="{StaticResource Vellum.Style.Button.Primary}" />
      <Button Content="Week" Style="{StaticResource Vellum.Style.Button.Outline}" />
      <Button Content="Month" Style="{StaticResource Vellum.Style.Button.Outline}" />
  </vellum:VellumButtonGroup>
  ```
- **Search Box**: `<vellum:VellumSearchBox Text="{Binding Query, UpdateSourceTrigger=PropertyChanged}" Placeholder="Search..." />`
- **Numeric Up/Down**: `<vellum:VellumNumericUpDown Value="{Binding Offset}" Minimum="0" Maximum="1000" SmallChange="5" Unit="px" />`
- **Toggle Switch**: `<vellum:VellumToggleSwitch IsChecked="{Binding IsActive}" OnText="Enabled" OffText="Disabled" />`
- **Color Picker**: `<vellum:VellumColorPicker SelectedColor="{Binding AccentColor, Mode=TwoWay}" />`
- **Date Picker**: `<vellum:VellumDatePicker SelectedDate="{Binding TargetDate, Mode=TwoWay}" />`
- **Segmented Control**: `<vellum:VellumSegmentedControl ItemsSource="{Binding Modes}" SelectedItem="{Binding SelectedMode}" />`
- **Sparkline**: `<vellum:VellumSparkline Values="{Binding History}" Type="Line" Stroke="{StaticResource Vellum.Brush.Primary}" ShowDots="True" />` (Type: Line, Area, Bar)
- **Log Viewer**: `<vellum:VellumLogViewer ItemsSource="{Binding TelemetryLogs}" Height="200" AutoScroll="True" />`
- **Command Palette**: `<vellum:VellumCommandPalette IsOpen="{Binding IsPaletteOpen, Mode=TwoWay}" />`
- **Badges**:
  - `<vellum:VellumBadge Text="Active" BadgeType="Success" />` (Primary, Secondary, Success, Warning, Danger, Info, Muted, Outline)
- **Status Indicator**:
  - `<vellum:VellumStatusIndicator Status="Online" />` (Online, Offline, Busy, Away, Warning)

---

## 6. Color & Brush Resource Keys
- Canvas Background: `{StaticResource Vellum.Brush.Background.Canvas}`
- Surface Background: `{StaticResource Vellum.Brush.Background.Surface}`
- Elevated Surface: `{StaticResource Vellum.Brush.Background.Elevated}`
- Borders: `{StaticResource Vellum.Brush.Border}`, `{StaticResource Vellum.Brush.Border.Subtle}`
- Brand Accents: `{StaticResource Vellum.Brush.Primary}`, `{StaticResource Vellum.Brush.Secondary}`
- Status Brushes: `{StaticResource Vellum.Brush.Success}`, `{StaticResource Vellum.Brush.Warning}`, `{StaticResource Vellum.Brush.Danger}`, `{StaticResource Vellum.Brush.Info}`
- Text Brushes: `{StaticResource Vellum.Brush.Text.Primary}`, `{StaticResource Vellum.Brush.Text.Secondary}`, `{StaticResource Vellum.Brush.Text.Muted}`

---

## 7. Icon Geometries (Path Data)
Access vector icons via `Geometry` resources in `Path` controls or `WindowIcon` / `Icon` properties:
- `Vellum.Icon.Geometry.Dashboard`
- `Vellum.Icon.Geometry.Table`
- `Vellum.Icon.Geometry.Settings`
- `Vellum.Icon.Geometry.Search`
- `Vellum.Icon.Geometry.Layers`
- `Vellum.Icon.Geometry.Terminal`
- `Vellum.Icon.Geometry.Filter`
- `Vellum.Icon.Geometry.Refresh`
- `Vellum.Icon.Geometry.Copy`
- `Vellum.Icon.Geometry.Check`
- `Vellum.Icon.Geometry.User`
- `Vellum.Icon.Geometry.Bell`
- `Vellum.Icon.Geometry.Sliders`
- `Vellum.Icon.Geometry.Palette`
- `Vellum.Icon.Geometry.Calendar`
