using System;
using System.Collections.Generic;
using System.Windows.Media.Imaging;
using SkiaSharp;

namespace Facet.Branding;

public interface IIconRenderer
{
    SKBitmap RenderIconBitmap(IIconDefinition app, int size, string iconsBaseDir, string? rootDir = null, Action<string>? logger = null);
    BitmapSource? RenderPreview(IIconDefinition app, string iconsBaseDir, string? rootDir = null, int size = 512);
    void SavePng(SKBitmap bitmap, string outputPath);
    void SaveAsIco(List<byte[]> pngByteArrays, List<(int Width, int Height)> dimensions, string outputPath);
    void SaveSvg(IIconDefinition app, string outputPath, int size, string iconsBaseDir, string? rootDir = null, Action<string>? logger = null);
    string RenderIconSvg(IIconDefinition app, int size, string iconsBaseDir, string? rootDir = null, Action<string>? logger = null);
}
