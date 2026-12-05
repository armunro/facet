namespace Facet.Branding.Models;

public class IconDefinition : IIconDefinition
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#1E88E4";
    public string SecondaryColor { get; set; } = string.Empty;
    public string BackgroundType { get; set; } = "Solid";
    public string GradientDirection { get; set; } = "Diagonal";
    public string Label { get; set; } = string.Empty;
    public string BootstrapIcon { get; set; } = string.Empty;
    public string CustomGlyphSvg { get; set; } = string.Empty;
    public string CustomGlyphColor { get; set; } = string.Empty;
    public string SvgOverride { get; set; } = string.Empty;
    public int? Padding { get; set; }
    public string ProjectPath { get; set; } = string.Empty;
    public string WorkingDirectory { get; set; } = string.Empty;
    public string ExecutablePath { get; set; } = string.Empty;
    public string FaviconPath { get; set; } = string.Empty;
    public string CatalystDirectory { get; set; } = string.Empty;
    public string IconPath { get; set; } = string.Empty;
}
