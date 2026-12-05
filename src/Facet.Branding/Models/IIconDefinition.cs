namespace Facet.Branding.Models;

public interface IIconDefinition
{
    string Name { get; set; }
    string Color { get; set; }
    string SecondaryColor { get; set; }
    string BackgroundType { get; set; }
    string GradientDirection { get; set; }
    string Label { get; set; }
    string BootstrapIcon { get; set; }
    string CustomGlyphSvg { get; set; }
    string CustomGlyphColor { get; set; }
    string SvgOverride { get; set; }
    int? Padding { get; set; }
    string ProjectPath { get; set; }
    string WorkingDirectory { get; set; }
    string ExecutablePath { get; set; }
    string FaviconPath { get; set; }
    string CatalystDirectory { get; set; }
    string IconPath { get; set; }
}
