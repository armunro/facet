# AGENTS.md — AI Agent Conventions for Vellum UI

This repository uses **Vellum UI** (`ARmunro.VellumUI`), a high-density dark slate WPF UI framework.

## Quick Rules for AI Assistants
1. **Theme**: Include `pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml` in `App.xaml`.
2. **Namespace**: `xmlns:vellum="clr-namespace:VellumUI.Controls;assembly=VellumUI"`.
3. **Density**: Keep padding/margins compact (2–8px), corner radii sharp (0–1px).
4. **Shell**: Prefer `VellumWindow` with `VellumTopMenu` and `VellumLeftNav`.
5. **Containers**: Use `VellumCard` and `VellumStatCard`.

---

## Control & Style Cheatsheet

### Core Controls
| Control | Purpose | Example / Key Properties |
|---|---|---|
| `vellum:VellumWindow` | Main Window Shell | `WindowIcon="{StaticResource Vellum.Icon.Geometry.Layers}"`, `<vellum:VellumWindow.TitleBarContent>` |
| `vellum:VellumTopMenu` | Top Header Navigation | `<vellum:VellumTopMenuItem Header="File" />` |
| `vellum:VellumLeftNav` | Left Navigation Sidebar | `<vellum:VellumNavSection Header="..."/>`, `<vellum:VellumNavItem Header="..." Icon="{StaticResource ...}" />` |
| `vellum:VellumCard` | Content Card Container | `Header="SUMMARY"`, `ShowTopAccent="True"`, `HighlightBrush="{StaticResource Vellum.Brush.Primary}"` |
| `vellum:VellumStatCard` | KPI / Stat Card | `Header="TOTAL"`, `Value="1,000"`, `SubText="+5%"`, `Trend="Up"`, `Icon="{StaticResource ...}"` |
| `vellum:VellumCallout` | Alert / Message Banner | `Title="Alert"`, `Message="..."`, `AccentBrush="{StaticResource Vellum.Brush.Warning}"` |
| `vellum:VellumButtonGroup` | Connected Button Strip | `<vellum:VellumButtonGroup> <Button ... /> <Button ... /> </vellum:VellumButtonGroup>` |
| `vellum:VellumSearchBox` | High-density search | `Text="{Binding SearchQuery}"`, `Placeholder="Search..."` |
| `vellum:VellumNumericUpDown` | Stepper numeric input | `Value="{Binding Val}"`, `Minimum="0"`, `Maximum="100"`, `Unit="px"` |
| `vellum:VellumToggleSwitch`| On/Off Switch | `IsChecked="{Binding IsEnabled}"`, `OnText="ON"`, `OffText="OFF"` |
| `vellum:VellumColorPicker` | Compact color picker | `SelectedColor="{Binding Color}"` |
| `vellum:VellumDatePicker`  | High-density date picker| `SelectedDate="{Binding Date}"` |
| `vellum:VellumSparkline`   | Mini vector sparkline | `Values="{Binding Data}"`, `Type="Line\|Area\|Bar"` |
| `vellum:VellumLogViewer`   | Realtime console/log | `ItemsSource="{Binding Logs}"`, `AutoScroll="True"` |
| `vellum:VellumCommandPalette`| Modal command launcher | `IsOpen="{Binding IsOpen, Mode=TwoWay}"` |
| `vellum:VellumBadge` | Status / Label Badge | `Text="Running"`, `BadgeType="Primary\|Secondary\|Success\|Warning\|Danger\|Info\|Muted\|Outline"` |
| `vellum:VellumStatusIndicator` | Connection/Presence Dot | `Status="Online\|Offline\|Busy\|Away\|Warning"` |

### Button Styles (`StaticResource`)
- `Vellum.Style.Button.Primary`
- `Vellum.Style.Button.Secondary`
- `Vellum.Style.Button.Surface`
- `Vellum.Style.Button.Outline`
- `Vellum.Style.Button.Ghost`
- `Vellum.Style.Button.Success`
- `Vellum.Style.Button.Danger`
- `Vellum.Style.Button.Icon`

### Brushes & Colors (`StaticResource`)
- Canvas Background: `Vellum.Brush.Background.Canvas` (`#090D16`)
- Surface Background: `Vellum.Brush.Background.Surface` (`#0F172A`)
- Elevated Surface: `Vellum.Brush.Background.Elevated` (`#1E293B`)
- Borders: `Vellum.Brush.Border`, `Vellum.Brush.Border.Subtle`
- Primary Accent: `Vellum.Brush.Primary` (`#0EA5E9`), Hover: `Vellum.Brush.Primary.Hover` (`#38BDF8`)
- Secondary Accent: `Vellum.Brush.Secondary` (`#8B5CF6`)
- Status: `Vellum.Brush.Success` (`#10B981`), `Vellum.Brush.Warning` (`#F59E0B`), `Vellum.Brush.Danger` (`#F43F5E`), `Vellum.Brush.Info` (`#06B6D4`)
- Text: `Vellum.Brush.Text.Primary` (`#F8FAFC`), `Vellum.Brush.Text.Secondary` (`#94A3B8`), `Vellum.Brush.Text.Muted` (`#64748B`)

### Icon Geometries (`StaticResource`)
`Vellum.Icon.Geometry.[Dashboard | Table | Settings | Search | Layers | Terminal | Filter | Refresh | Copy | Check | User | Bell | Sliders | Palette | Calendar]`
