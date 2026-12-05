using System;
using System.IO;
using Facet.Branding;
using Facet.Branding.Models;
using Facet.Branding.Services;
using SkiaSharp;
using Svg.Skia;
using Xunit;

namespace Facet.Branding.Tests;

public class IconGenerationTests
{
    [Fact]
    public void IconGenerator_RendersCompleteSvgOverride()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "FacetBrandingTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 100 100"">
                <circle cx=""50"" cy=""50"" r=""40"" fill=""#ff5500""/>
                <polygon points=""30,70 70,70 50,30"" fill=""#ffffff""/>
            </svg>";

            var app = new IconDefinition
            {
                Name = "SvgApp",
                SvgOverride = svgContent
            };

            var generator = new IconGenerator();
            using var bitmap = generator.RenderIconBitmap(app, 512, tempDir);

            Assert.NotNull(bitmap);
            Assert.Equal(512, bitmap.Width);
            Assert.Equal(512, bitmap.Height);

            // Generate files to ensure ICO and PNGs are created without error
            generator.GenerateIcon(app, tempDir);

            string mainPng = Path.Combine(tempDir, "SvgApp", "SvgApp.png");
            string ico = Path.Combine(tempDir, "SvgApp", "favicon.ico");
            string png32 = Path.Combine(tempDir, "SvgApp", "favicon-32x32.png");

            Assert.True(File.Exists(mainPng));
            Assert.True(File.Exists(ico));
            Assert.True(File.Exists(png32));
            Assert.True(new FileInfo(mainPng).Length > 0);
            Assert.True(new FileInfo(ico).Length > 0);

            // Also check that all multi-resolution favicons are generated and non-empty
            string png16 = Path.Combine(tempDir, "SvgApp", "favicon-16x16.png");
            string png48 = Path.Combine(tempDir, "SvgApp", "favicon-48x48.png");
            Assert.True(File.Exists(png16));
            Assert.True(File.Exists(png48));
            Assert.True(new FileInfo(png16).Length > 0);
            Assert.True(new FileInfo(png48).Length > 0);
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    [Fact]
    public void IconGenerator_RendersCustomGlyphSvg()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "FacetBrandingTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            string glyphSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 24 24"">
                <path d=""M12 2L2 7l10 5 10-5-10-5zM2 17l10 5 10-5M2 12l10 5 10-5""/>
            </svg>";

            var app = new IconDefinition
            {
                Name = "CustomGlyphApp",
                Color = "#8957e5",
                CustomGlyphSvg = glyphSvg,
                CustomGlyphColor = "#FFFF00"
            };

            var generator = new IconGenerator();
            using var bitmap = generator.RenderIconBitmap(app, 512, tempDir);

            Assert.NotNull(bitmap);
            Assert.Equal(512, bitmap.Width);
            Assert.Equal(512, bitmap.Height);

            generator.GenerateIcon(app, tempDir);

            string mainPng = Path.Combine(tempDir, "CustomGlyphApp", "CustomGlyphApp.png");
            string ico = Path.Combine(tempDir, "CustomGlyphApp", "favicon.ico");
            string svgPath = Path.Combine(tempDir, "CustomGlyphApp", "CustomGlyphApp.svg");

            Assert.True(File.Exists(mainPng));
            Assert.True(File.Exists(ico));
            Assert.True(File.Exists(svgPath));

            string svgContent = File.ReadAllText(svgPath);
            Assert.Contains("<svg", svgContent);
            Assert.Contains("</svg>", svgContent);
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    [Fact]
    public void IconGenerator_RendersRawPathDataCustomGlyph()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "FacetBrandingTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            string rawPath = "M10 10 H 90 V 90 H 10 Z";

            var app = new IconDefinition
            {
                Name = "RawPathApp",
                Color = "#238636",
                CustomGlyphSvg = rawPath,
                CustomGlyphColor = "#FFFFFF"
            };

            var generator = new IconGenerator();
            using var bitmap = generator.RenderIconBitmap(app, 512, tempDir);

            Assert.NotNull(bitmap);
            Assert.Equal(512, bitmap.Width);
            Assert.Equal(512, bitmap.Height);

            generator.GenerateIcon(app, tempDir);

            string mainPng = Path.Combine(tempDir, "RawPathApp", "RawPathApp.png");
            string ico = Path.Combine(tempDir, "RawPathApp", "favicon.ico");

            Assert.True(File.Exists(mainPng));
            Assert.True(File.Exists(ico));
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    [Fact]
    public void IconGenerator_SvgOverride_AlwaysPreservesFullVectorColors()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "FacetBrandingTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            // SVG with a dark background (#0F0623) and purple element (#B03BFF)
            string multiColorSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 100 100"">
                <rect width=""100"" height=""100"" fill=""#0f0623""/>
                <circle cx=""50"" cy=""50"" r=""25"" fill=""#b03bff""/>
            </svg>";

            var appSvgOverride = new IconDefinition
            {
                Name = "SvgOverrideApp",
                SvgOverride = multiColorSvg,
                CustomGlyphColor = "#FFFFFF" // Even if CustomGlyphColor has a value, SvgOverride should NOT be tinted
            };

            var generator = new IconGenerator();
            using var bitmap = generator.RenderIconBitmap(appSvgOverride, 100, tempDir);
            Assert.NotNull(bitmap);

            // Center pixel (circle) should be purple (#B03BFF), NOT white
            var centerPixel = bitmap.GetPixel(50, 50);
            Assert.True(centerPixel.Red > 150, $"Expected Red > 150 but was {centerPixel.Red}");
            Assert.True(centerPixel.Green < 80, $"Expected Green < 80 but was {centerPixel.Green}");
            Assert.True(centerPixel.Blue > 200, $"Expected Blue > 200 but was {centerPixel.Blue}");

            // Background pixel should be dark purple/black (#0F0623), NOT white
            var cornerPixel = bitmap.GetPixel(10, 10);
            Assert.True(cornerPixel.Red < 30, $"Expected Red < 30 but was {cornerPixel.Red}");
            Assert.True(cornerPixel.Green < 30, $"Expected Green < 30 but was {cornerPixel.Green}");
            Assert.True(cornerPixel.Blue < 60, $"Expected Blue < 60 but was {cornerPixel.Blue}");
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    [Fact]
    public void IconGenerator_CustomGlyphSvg_SupportsColorPreservationAndTinting()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "FacetBrandingTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            string redGlyphSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 100 100"">
                <circle cx=""50"" cy=""50"" r=""40"" fill=""#FF0000""/>
            </svg>";

            // 1. Untinted Custom Glyph SVG (CustomGlyphColor is empty) -> preserves original red
            var appUntinted = new IconDefinition
            {
                Name = "UntintedGlyphApp",
                Color = "#1E88E4",
                CustomGlyphSvg = redGlyphSvg,
                CustomGlyphColor = ""
            };

            var generator = new IconGenerator();
            using var bitmapUntinted = generator.RenderIconBitmap(appUntinted, 100, tempDir);
            Assert.NotNull(bitmapUntinted);

            var centerUntinted = bitmapUntinted.GetPixel(50, 50);
            Assert.Equal(255, centerUntinted.Red);
            Assert.Equal(0, centerUntinted.Green);
            Assert.Equal(0, centerUntinted.Blue);

            // 2. Tinted Custom Glyph SVG (CustomGlyphColor is green #00FF00) -> turns glyph green
            var appTinted = new IconDefinition
            {
                Name = "TintedGlyphApp",
                Color = "#1E88E4",
                CustomGlyphSvg = redGlyphSvg,
                CustomGlyphColor = "#00FF00"
            };

            using var bitmapTinted = generator.RenderIconBitmap(appTinted, 100, tempDir);
            Assert.NotNull(bitmapTinted);

            var centerTinted = bitmapTinted.GetPixel(50, 50);
            Assert.Equal(0, centerTinted.Red);
            Assert.Equal(255, centerTinted.Green);
            Assert.Equal(0, centerTinted.Blue);
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    [Fact]
    public void IconGenerator_RendersSolidBackgroundCorrectly()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "FacetBrandingTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            var app = new IconDefinition
            {
                Name = "SolidApp",
                Color = "#FF0000", // Pure red
                BackgroundType = "Solid",
                Label = ""
            };

            var generator = new IconGenerator();
            using var bitmap = generator.RenderIconBitmap(app, 100, tempDir);
            Assert.NotNull(bitmap);

            // Sample corner and center pixels inside the rounded rect
            var pixelCenter = bitmap.GetPixel(50, 50);
            var pixelTop = bitmap.GetPixel(50, 20);
            var pixelBottom = bitmap.GetPixel(50, 80);

            // All should be pure red (#FF0000)
            Assert.Equal(255, pixelCenter.Red);
            Assert.Equal(0, pixelCenter.Green);
            Assert.Equal(0, pixelCenter.Blue);

            Assert.Equal(255, pixelTop.Red);
            Assert.Equal(0, pixelTop.Green);
            Assert.Equal(0, pixelTop.Blue);

            Assert.Equal(255, pixelBottom.Red);
            Assert.Equal(0, pixelBottom.Green);
            Assert.Equal(0, pixelBottom.Blue);
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    [Fact]
    public void IconGenerator_RendersTwoPartGradientCorrectly()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "FacetBrandingTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            var app = new IconDefinition
            {
                Name = "GradientApp",
                Color = "#FF0000",          // Start: Pure red
                SecondaryColor = "#0000FF", // End: Pure blue
                BackgroundType = "Gradient",
                GradientDirection = "Vertical",
                Label = ""
            };

            var generator = new IconGenerator();
            using var bitmap = generator.RenderIconBitmap(app, 100, tempDir);
            Assert.NotNull(bitmap);

            var topPixel = bitmap.GetPixel(50, 15);
            var bottomPixel = bitmap.GetPixel(50, 85);

            // Top should be predominantly red
            Assert.True(topPixel.Red > 200, $"Expected top red > 200, got {topPixel.Red}");
            Assert.True(topPixel.Blue < 60, $"Expected top blue < 60, got {topPixel.Blue}");

            // Bottom should be predominantly blue
            Assert.True(bottomPixel.Blue > 200, $"Expected bottom blue > 200, got {bottomPixel.Blue}");
            Assert.True(bottomPixel.Red < 60, $"Expected bottom red < 60, got {bottomPixel.Red}");
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    [Fact]
    public void IconGenerator_CosmicSvg_RendersWithoutWhiteout()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "FacetBrandingTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            string cosmicSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 100 100"">
                <defs>
                    <linearGradient id=""grad"" x1=""0%"" y1=""0%"" x2=""100%"" y2=""100%"">
                        <stop offset=""0%"" stop-color=""#ff0077""/>
                        <stop offset=""100%"" stop-color=""#7700ff""/>
                    </linearGradient>
                </defs>
                <rect width=""100"" height=""100"" fill=""url(#grad)""/>
                <circle cx=""50"" cy=""50"" r=""20"" fill=""#ffffff""/>
            </svg>";

            var app = new IconDefinition
            {
                Name = "CosmicApp",
                SvgOverride = cosmicSvg
            };

            var generator = new IconGenerator();
            using var bitmap = generator.RenderIconBitmap(app, 100, tempDir);
            Assert.NotNull(bitmap);

            // Sample corner pixel (should be gradient color, NOT pure white #FFFFFF)
            var cornerPixel = bitmap.GetPixel(15, 15);
            Assert.False(cornerPixel.Red > 250 && cornerPixel.Green > 250 && cornerPixel.Blue > 250,
                $"Expected gradient background, but got whiteout: {cornerPixel}");
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    [Fact]
    public void SkiaIconRenderer_RenderIconSvg_OutputsValidSvgWithLabelAndGradient()
    {
        var renderer = new SkiaIconRenderer();
        var app = new IconDefinition
        {
            Name = "SvgTestApp",
            Color = "#FF0000",
            SecondaryColor = "#0000FF",
            BackgroundType = "Gradient",
            GradientDirection = "Vertical",
            Label = "SVG"
        };

        string svg = renderer.RenderIconSvg(app, 512, ".");
        Assert.NotNull(svg);
        Assert.Contains("<linearGradient", svg);
        Assert.Contains("viewBox=\"0 0 512 512\"", svg);

        var skSvg = new SKSvg();
        skSvg.FromSvg(svg);
        Assert.NotNull(skSvg.Picture);

        using var bitmap = new SKBitmap(512, 512);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.Transparent);
            canvas.DrawPicture(skSvg.Picture);
        }

        var topPixel = bitmap.GetPixel(256, 100);
        var bottomPixel = bitmap.GetPixel(256, 450);

        // Top should be reddish, bottom should be bluish
        Assert.True(topPixel.Red > 150 && topPixel.Blue < 100, $"Top pixel was {topPixel}");
        Assert.True(bottomPixel.Blue > 150 && bottomPixel.Red < 100, $"Bottom pixel was {bottomPixel}");
    }

    [Fact]
    public void SkiaIconRenderer_RenderIconSvg_OutputsValidSvgWithDefaultGradient()
    {
        var renderer = new SkiaIconRenderer();
        var app = new IconDefinition
        {
            Name = "SvgTestAppDefaultGrad",
            Color = "#1E88E4",
            SecondaryColor = string.Empty,
            BackgroundType = "Gradient",
            GradientDirection = "Vertical",
            Label = "SVG"
        };

        string svg = renderer.RenderIconSvg(app, 512, ".");
        Assert.NotNull(svg);
        Assert.Contains("<linearGradient", svg);
        Assert.Contains("viewBox=\"0 0 512 512\"", svg);

        var skSvg = new SKSvg();
        skSvg.FromSvg(svg);
        Assert.NotNull(skSvg.Picture);

        using var bitmap = new SKBitmap(512, 512);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.Transparent);
            canvas.DrawPicture(skSvg.Picture);
        }

        var topPixel = bitmap.GetPixel(256, 50);
        var bottomPixel = bitmap.GetPixel(256, 450);

        // Default gradient: top is lighter (higher RGB), bottom is darker (lower RGB)
        Assert.True(topPixel.Red > bottomPixel.Red, $"Expected top red {topPixel.Red} > bottom red {bottomPixel.Red}");
        Assert.True(topPixel.Green > bottomPixel.Green, $"Expected top green {topPixel.Green} > bottom green {bottomPixel.Green}");
        Assert.True(topPixel.Blue > bottomPixel.Blue, $"Expected top blue {topPixel.Blue} > bottom blue {bottomPixel.Blue}");
    }

    [Fact]
    public void SkiaIconRenderer_RenderIconSvg_ImplicitGradientWhenSecondaryColorPresent()
    {
        var renderer = new SkiaIconRenderer();
        var app = new IconDefinition
        {
            Name = "SvgTestAppImplicitGrad",
            Color = "#FF0000",
            SecondaryColor = "#00FF00",
            BackgroundType = "", // Implicit gradient
            GradientDirection = "Horizontal"
        };

        string svg = renderer.RenderIconSvg(app, 512, ".");
        Assert.NotNull(svg);
        Assert.Contains("<linearGradient", svg);
        Assert.Contains("viewBox=\"0 0 512 512\"", svg);
    }

    [Fact]
    public void IconGenerator_RenderIconSvg_And_SaveSvg_WorkCorrectly()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "FacetSvgTest2_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            var generator = new IconGenerator();
            var app = new IconDefinition
            {
                Name = "DirectSvgApp",
                Color = "#112233",
                SecondaryColor = "#445566",
                BackgroundType = "Gradient",
                GradientDirection = "Horizontal",
                CustomGlyphSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 10 pen""><circle cx=""5"" cy=""5"" r=""4"" fill=""white"" /></svg>",
                CustomGlyphColor = "#FFFFFF"
            };

            string svg = generator.RenderIconSvg(app, 256, tempDir);
            Assert.NotNull(svg);
            Assert.Contains("<svg", svg);
            Assert.Contains("</svg>", svg);

            string targetFile = Path.Combine(tempDir, "nested", "icon.svg");
            generator.SaveSvg(app, targetFile, 256, tempDir);

            Assert.True(File.Exists(targetFile));
            string savedContent = File.ReadAllText(targetFile);
            Assert.Contains("<svg", savedContent);
            Assert.Contains("</svg>", savedContent);
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    [Fact]
    public void SkiaIconRenderer_RenderIconSvg_RespectsGlyphTint_ForCustomGlyphSvg()
    {
        var renderer = new SkiaIconRenderer();
        var app = new IconDefinition
        {
            Name = "TintTestApp",
            Color = "#0000FF", // Blue background
            CustomGlyphSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 100 100""><rect x=""25"" y=""25"" width=""50"" height=""50"" fill=""#000000"" /></svg>",
            CustomGlyphColor = "#FF0000" // Red glyph tint
        };

        string svg = renderer.RenderIconSvg(app, 512, ".");
        Assert.NotNull(svg);

        var skSvg = new SKSvg();
        skSvg.FromSvg(svg);
        Assert.NotNull(skSvg.Picture);

        using var bitmap = new SKBitmap(512, 512);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.Transparent);
            canvas.DrawPicture(skSvg.Picture);
        }

        var glyphPixel = bitmap.GetPixel(256, 256);
        Assert.True(glyphPixel.Red > 200, $"Expected Red > 200 for tinted glyph but got {glyphPixel.Red}");
        Assert.True(glyphPixel.Green < 50, $"Expected Green < 50 for tinted glyph but got {glyphPixel.Green}");
        Assert.True(glyphPixel.Blue < 50, $"Expected Blue < 50 for tinted glyph but got {glyphPixel.Blue}");
    }

    [Fact]
    public void SkiaIconRenderer_RenderIconSvg_RespectsGlyphTint_ForBootstrapIcon()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "FacetBootstrapTintTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            string cacheDir = Path.Combine(tempDir, "_bootstrap_cache");
            Directory.CreateDirectory(cacheDir);
            string fakeBootstrapSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 16 16"" fill=""currentColor""><rect width=""16"" height=""16""/></svg>";
            File.WriteAllText(Path.Combine(cacheDir, "fake-icon.svg"), fakeBootstrapSvg);

            var renderer = new SkiaIconRenderer();
            var app = new IconDefinition
            {
                Name = "BootstrapTintApp",
                Color = "#000000",
                BootstrapIcon = "fake-icon",
                CustomGlyphColor = "#00FF00" // Green
            };

            string svg = renderer.RenderIconSvg(app, 512, tempDir);
            Assert.NotNull(svg);

            var skSvg = new SKSvg();
            skSvg.FromSvg(svg);
            Assert.NotNull(skSvg.Picture);

            using var bitmap = new SKBitmap(512, 512);
            using (var canvas = new SKCanvas(bitmap))
            {
                canvas.Clear(SKColors.Transparent);
                canvas.DrawPicture(skSvg.Picture);
            }

            var glyphPixel = bitmap.GetPixel(256, 256);
            Assert.True(glyphPixel.Green > 200, $"Expected Green > 200 for bootstrap glyph but got {glyphPixel.Green}");
            Assert.True(glyphPixel.Red < 50, $"Expected Red < 50 for bootstrap glyph but got {glyphPixel.Red}");
            Assert.True(glyphPixel.Blue < 50, $"Expected Blue < 50 for bootstrap glyph but got {glyphPixel.Blue}");
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    [Fact]
    public void SkiaIconRenderer_RenderIconSvg_BootstrapIconDefaultsToWhite_NotBlack()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "FacetBootstrapWhiteTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            string cacheDir = Path.Combine(tempDir, "_bootstrap_cache");
            Directory.CreateDirectory(cacheDir);
            string fakeBootstrapSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 16 16"" fill=""currentColor""><rect width=""16"" height=""16""/></svg>";
            File.WriteAllText(Path.Combine(cacheDir, "fake-white-icon.svg"), fakeBootstrapSvg);

            var renderer = new SkiaIconRenderer();
            var app = new IconDefinition
            {
                Name = "BootstrapWhiteApp",
                Color = "#1E88E4", // Blue background
                BootstrapIcon = "fake-white-icon",
                CustomGlyphColor = "" // Empty should default to white!
            };

            string svg = renderer.RenderIconSvg(app, 512, tempDir);
            Assert.NotNull(svg);

            var skSvg = new SKSvg();
            skSvg.FromSvg(svg);
            Assert.NotNull(skSvg.Picture);

            using var bitmap = new SKBitmap(512, 512);
            using (var canvas = new SKCanvas(bitmap))
            {
                canvas.Clear(SKColors.Transparent);
                canvas.DrawPicture(skSvg.Picture);
            }

            var glyphPixel = bitmap.GetPixel(256, 256);
            // Default bootstrap glyph must be white, not black
            Assert.True(glyphPixel.Red > 200 && glyphPixel.Green > 200 && glyphPixel.Blue > 200,
                $"Expected white glyph (>200 RGB), but was Red={glyphPixel.Red}, Green={glyphPixel.Green}, Blue={glyphPixel.Blue}");
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    [Fact]
    public void SkiaIconRenderer_LoadsSvgInputsRelativeToProjectParent()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "FacetSkiaRelativeSvgTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            string projDir = Path.Combine(tempDir, "SvgProj");
            Directory.CreateDirectory(projDir);
            string csprojPath = Path.Combine(projDir, "SvgProj.csproj");
            File.WriteAllText(csprojPath, "<Project Sdk=\"Microsoft.NET.Sdk\"/>");

            string iconsDir = Path.Combine(projDir, "assets");
            Directory.CreateDirectory(iconsDir);
            string customGlyphPath = Path.Combine(iconsDir, "glyph.svg");
            File.WriteAllText(customGlyphPath, "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 100 100\"><circle cx=\"50\" cy=\"50\" r=\"40\" fill=\"white\"/></svg>");

            var iconRenderer = new SkiaIconRenderer();

            var app = new IconDefinition
            {
                Name = "SvgProj",
                Color = "#222222",
                ProjectPath = csprojPath,
                CustomGlyphSvg = @"assets\glyph.svg" // Relative to project parent
            };

            using var bmp = iconRenderer.RenderIconBitmap(app, 64, Path.Combine(tempDir, "global-icons"), tempDir);
            Assert.NotNull(bmp);
            Assert.Equal(64, bmp.Width);
            Assert.Equal(64, bmp.Height);
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    [Fact]
    public void SkiaIconRenderer_LoadsSvgRelativeToExecutableDirectory_WhenOnlyExecutableIsSet()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "FacetSkiaExecRelativeSvgTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            string execDir = Path.Combine(tempDir, "Binaries");
            Directory.CreateDirectory(execDir);
            string exePath = Path.Combine(execDir, "App.exe");
            File.WriteAllText(exePath, "fake");

            string iconsDir = Path.Combine(execDir, "assets");
            Directory.CreateDirectory(iconsDir);
            string customGlyphPath = Path.Combine(iconsDir, "glyph.svg");
            File.WriteAllText(customGlyphPath, "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 100 100\"><rect width=\"100\" height=\"100\" fill=\"white\"/></svg>");

            var iconRenderer = new SkiaIconRenderer();

            var app = new IconDefinition
            {
                Name = "ExecApp",
                Color = "#333333",
                ExecutablePath = exePath,
                CustomGlyphSvg = @"assets\glyph.svg" // Relative to executable directory
            };

            using var bmp = iconRenderer.RenderIconBitmap(app, 64, Path.Combine(tempDir, "global-icons"), tempDir);
            Assert.NotNull(bmp);
            Assert.Equal(64, bmp.Width);
            Assert.Equal(64, bmp.Height);
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    [Fact]
    public void SkiaIconRenderer_CustomPadding_RendersLargerGlyphWhenPaddingIsZero()
    {
        var renderer = new SkiaIconRenderer();
        string squareSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 100 100"">
            <rect width=""100"" height=""100"" fill=""#FFFFFF""/>
        </svg>";

        var appZeroPadding = new IconDefinition
        {
            Name = "ZeroPad",
            Color = "#000000",
            CustomGlyphSvg = squareSvg,
            CustomGlyphColor = "#FFFFFF",
            Padding = 0
        };

        var appDefaultPadding = new IconDefinition
        {
            Name = "DefaultPad",
            Color = "#000000",
            CustomGlyphSvg = squareSvg,
            CustomGlyphColor = "#FFFFFF",
            Padding = null // Defaults to ~22%
        };

        using var bmpZero = renderer.RenderIconBitmap(appZeroPadding, 100, ".");
        using var bmpDefault = renderer.RenderIconBitmap(appDefaultPadding, 100, ".");

        Assert.NotNull(bmpZero);
        Assert.NotNull(bmpDefault);

        // Near edge at x=5, y=50:
        // Zero padding glyph should fill near the edge (white pixel)
        // Default padding glyph (~22% padding) should have background color (black pixel) at x=5
        var pixelZero = bmpZero.GetPixel(5, 50);
        var pixelDefault = bmpDefault.GetPixel(5, 50);

        Assert.True(pixelZero.Red > 200 && pixelZero.Green > 200 && pixelZero.Blue > 200,
            $"Expected white near edge for zero padding, but got {pixelZero}");

        Assert.True(pixelDefault.Red < 50 && pixelDefault.Green < 50 && pixelDefault.Blue < 50,
            $"Expected black background near edge for default padding, but got {pixelDefault}");
    }
}
