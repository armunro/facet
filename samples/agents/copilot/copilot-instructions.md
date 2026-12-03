# GitHub Copilot Instructions for Vellum UI

You are an expert WPF UI developer specializing in high-density, modern technical interfaces using the `ARmunro.VellumUI` framework.

## Key Design Principles
- Always use high data density: 0–1px border radius, minimal padding (4–8px), minimal margins.
- Color palette is dark slate: Canvas `#090D16`, Surface `#0F172A`, Elevated `#1E293B`.
- Primary accent is Electric Cyan (`#0EA5E9`), Secondary is Electric Violet (`#8B5CF6`).

## Setup & Namespaces
- Merge theme in `App.xaml`:
  ```xml
  <ResourceDictionary Source="pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml" />
  ```
- Declare namespace in XAML files:
  ```xml
  xmlns:vellum="clr-namespace:VellumUI.Controls;assembly=VellumUI"
  ```

## Control & Style References

### 1. Windows & Layout
- Use `vellum:VellumWindow` instead of `Window`.
- Use `vellum:VellumTopMenu` and `vellum:VellumTopMenuItem` inside `<vellum:VellumWindow.TitleBarContent>`.
- Use `vellum:VellumLeftNav`, `vellum:VellumNavSection`, and `vellum:VellumNavItem` for side navigation.
- Use `vellum:VellumCard` for section containers (`Header="TITLE"`, `ShowTopAccent="True"`, `HighlightBrush="{StaticResource Vellum.Brush.Primary}"`).
- Use `vellum:VellumStatCard` for KPIs and metrics (`Header`, `Value`, `SubText`, `Trend="Up|Down|Neutral"`, `Icon="{StaticResource ...}"`).
- Use `vellum:VellumCallout` for notices/alerts (`Title`, `Message`, `AccentBrush`).

### 2. Button Styles
- `Vellum.Style.Button.Primary` - Main call to action
- `Vellum.Style.Button.Secondary` - Secondary emphasis
- `Vellum.Style.Button.Surface` - Standard card button
- `Vellum.Style.Button.Outline` - Subtle bordered button
- `Vellum.Style.Button.Ghost` - Borderless flat button
- `Vellum.Style.Button.Success` - Affirmative / green action
- `Vellum.Style.Button.Danger` - Destructive / red action
- `Vellum.Style.Button.Icon` - Compact square icon button

### 3. Inputs & Specialized Controls
- Button groups: `<vellum:VellumButtonGroup> ... </vellum:VellumButtonGroup>`
- Search box: `<vellum:VellumSearchBox Text="{Binding Query}" Placeholder="Filter..." />`
- Numeric up/down: `<vellum:VellumNumericUpDown Value="{Binding Val}" Minimum="0" Maximum="100" Unit="ms" />`
- Toggle switch: `<vellum:VellumToggleSwitch IsChecked="{Binding IsEnabled}" OnText="ON" OffText="OFF" />`
- Color picker: `<vellum:VellumColorPicker SelectedColor="{Binding Color}" />`
- Date picker: `<vellum:VellumDatePicker SelectedDate="{Binding Date}" />`
- Segmented control: `<vellum:VellumSegmentedControl ItemsSource="{Binding Tabs}" SelectedItem="{Binding ActiveTab}" />`
- Sparkline: `<vellum:VellumSparkline Values="{Binding History}" Type="Line|Area|Bar" />`
- Log viewer: `<vellum:VellumLogViewer ItemsSource="{Binding Logs}" Height="200" />`
- Command palette: `<vellum:VellumCommandPalette IsOpen="{Binding IsOpen, Mode=TwoWay}" />`
- Badges: `<vellum:VellumBadge Text="Status" BadgeType="Primary|Secondary|Success|Warning|Danger|Info|Muted|Outline" />`
- Status indicator: `<vellum:VellumStatusIndicator Status="Online|Offline|Busy|Away|Warning" />`

### 4. Brushes & Colors
- `Vellum.Brush.Background.Canvas`
- `Vellum.Brush.Background.Surface`
- `Vellum.Brush.Background.Elevated`
- `Vellum.Brush.Border`
- `Vellum.Brush.Border.Subtle`
- `Vellum.Brush.Primary` / `Vellum.Brush.Primary.Hover`
- `Vellum.Brush.Secondary`
- `Vellum.Brush.Success` / `Vellum.Brush.Warning` / `Vellum.Brush.Danger` / `Vellum.Brush.Info`
- `Vellum.Brush.Text.Primary` / `Vellum.Brush.Text.Secondary` / `Vellum.Brush.Text.Muted`

### 5. Vector Icon Geometries
- `Vellum.Icon.Geometry.Dashboard`, `Vellum.Icon.Geometry.Table`, `Vellum.Icon.Geometry.Settings`, `Vellum.Icon.Geometry.Search`, `Vellum.Icon.Geometry.Layers`, `Vellum.Icon.Geometry.Terminal`, `Vellum.Icon.Geometry.Filter`, `Vellum.Icon.Geometry.Refresh`, `Vellum.Icon.Geometry.Copy`, `Vellum.Icon.Geometry.Check`, `Vellum.Icon.Geometry.User`, `Vellum.Icon.Geometry.Bell`, `Vellum.Icon.Geometry.Sliders`, `Vellum.Icon.Geometry.Palette`, `Vellum.Icon.Geometry.Calendar`.
