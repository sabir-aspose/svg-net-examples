# Aspose.Svg.Rendering.Xps

## [Aspose.Svg.Rendering.Xps.XpsRenderingOptions](https://reference.aspose.com/svg/net/aspose.svg.rendering.xps/xpsrenderingoptions/xpsrenderingoptions/)

```csharp
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;
using Aspose.Svg.IO;

class Program
{
    static void Main()
    {
        // Load the SVG document
        var doc = new SVGDocument("input.svg");

        // Create XPS rendering options (default settings)
        var options = new XpsRenderingOptions();

        // Provider that creates the output XPS file
        var provider = new FileCreateStreamProvider("output.xps");

        // Create the XPS device with the options and provider
        using var device = new XpsDevice(options, provider);

        // Render the SVG to XPS
        using var renderer = new SvgRenderer();
        renderer.Render(device, doc);
    }
}
```

## [Aspose.Svg.Rendering.Xps.XpsDevice.XpsGraphicContext](https://reference.aspose.com/svg/net/aspose.svg.rendering.xps/xpsdevice.xpsgraphiccontext/xpsgraphiccontext/)

```csharp
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // Create an instance of XpsGraphicContext
        var context = new XpsGraphicContext();
        // The object can be used with XpsDevice for rendering (not shown here).
    }
}
```

## [Aspose.Svg.Rendering.Xps.XpsDevice](https://reference.aspose.com/svg/net/aspose.svg.rendering.xps/xpsdevice/xpsdevice/)

```csharp
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;
using Aspose.Svg.IO;

class Program
{
    static void Main()
    {
        // Load SVG document
        var doc = new SVGDocument("input.svg");

        // Create rendering options
        var options = new XpsRenderingOptions();

        // Create stream provider for output file
        var provider = new FileCreateStreamProvider("output.xps");

        // Create XPS device with options and provider
        using var device = new XpsDevice(options, provider);

        // Render SVG to XPS
        using var renderer = new SvgRenderer();
        renderer.Render(device, doc);
    }
}
```

# Aspose.Svg.Rendering

## [Aspose.Svg.Rendering.RenderingOptions](https://reference.aspose.com/svg/net/aspose.svg.rendering/renderingoptions/backgroundcolor/)

```csharp
using System.Drawing;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Create a RenderingOptions instance
        var options = new RenderingOptions();

        // Set background color for the rendered pages
        options.BackgroundColor = Color.LightGray;

        // Configure page sizing to fit the SVG content
        options.PageSetup.Sizing = SizingType.FitContent;

        // Access CSS options (read‑only property)
        var cssOptions = options.Css;
    }
}
```

## [Aspose.Svg.Rendering.CssOptions](https://reference.aspose.com/svg/net/aspose.svg.rendering/cssoptions/mediatype/)

```csharp
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // CssOptions instances are created internally by the rendering engine.
        CssOptions options = null;
        // Example of setting the MediaType property (when an instance is available):
        // options.MediaType = MediaType.Print;
    }
}
```

## [Aspose.Svg.Rendering.TextInfo](https://reference.aspose.com/svg/net/aspose.svg.rendering/textinfo/glyphinfos/)

```csharp
using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load an SVG document
        using var document = new SVGDocument("input.svg");

        // Configure image rendering options (PNG output)
        var options = new ImageRenderingOptions(ImageFormat.Png);
        using var device = new ImageDevice(options, "output.png");

        // Render the SVG to the image device
        using var renderer = new SvgRenderer();
        renderer.Render(device, document);

        // Retrieve TextInfo objects produced during rendering (if available)
        var textInfos = device.TextInfos;
        foreach (var ti in textInfos)
        {
            Console.WriteLine($"Glyph count: {ti.GlyphInfos.Count}");
        }
    }
}
```

## [Aspose.Svg.Rendering.SvgRenderer](https://reference.aspose.com/svg/net/aspose.svg.rendering/svgrenderer/svgrenderer/)

```csharp
using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load SVG document
        var doc = new SVGDocument("input.svg");

        // Configure rendering options
        var options = new ImageRenderingOptions(ImageFormat.Png);
        options.PageSetup.Sizing = SizingType.FitContent;
        options.Text.UseHinting = true;

        // Create device and renderer
        using var device = new ImageDevice(options, "output.png");
        using var renderer = new SvgRenderer();

        // Render SVG to PNG
        renderer.Render(device, doc);
    }
}
```

## [Aspose.Svg.Rendering.RendererTSource](https://reference.aspose.com/svg/net/aspose.svg.rendering/renderer-1/)

```csharp
using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load an SVG document
        using var document = new SVGDocument("input.svg");

        // Configure image rendering options (default PNG)
        var options = new ImageRenderingOptions();

        // Create an image device for the output file
        using var device = new ImageDevice(options, "output.png");

        // SvgRenderer derives from Renderer<SVGDocument>
        using var renderer = new SvgRenderer();

        // Render the SVG document to the image device
        renderer.Render(device, document);
    }
}
```

## [Aspose.Svg.Rendering.Renderer](https://reference.aspose.com/svg/net/aspose.svg.rendering/renderer/)

```csharp
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Create an instance of Renderer and dispose it automatically
        using var renderer = new Renderer();
        // No further actions required for this minimal example
    }
}
```

## [Aspose.Svg.Rendering.SizingType](https://reference.aspose.com/svg/net/aspose.svg.rendering/sizingtype/)

```csharp
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        var options = new ImageRenderingOptions();
        options.PageSetup.Sizing = SizingType.FitContent;
        // The enum SizingType is demonstrated by setting the page sizing.
    }
}
```

## [Aspose.Svg.Rendering.PageSetup](https://reference.aspose.com/svg/net/aspose.svg.rendering/pagesetup/anypage/)

```csharp
using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Create rendering options
        var options = new ImageRenderingOptions();

        // Configure PageSetup to fit the SVG content
        options.PageSetup.Sizing = SizingType.FitContent;

        // Display the configured sizing type
        Console.WriteLine($"PageSetup Sizing: {options.PageSetup.Sizing}");
    }
}
```

## [Aspose.Svg.Rendering.GraphicContext](https://reference.aspose.com/svg/net/aspose.svg.rendering/graphiccontext/characterspacing/)

```csharp
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Create a new GraphicContext instance
        var gc = new GraphicContext();

        // Set some graphic properties
        gc.LineWidth = 2.0f;
        gc.FontSize = 12.0f;
        gc.MiterLimit = 10.0f;

        // Clone the context
        var clonedContext = gc.Clone();

        // Access a read‑only property (TextInfo is provided internally during rendering)
        var textInfo = gc.TextInfo;
    }
}
```

## [Aspose.Svg.Rendering.MediaType](https://reference.aspose.com/svg/net/aspose.svg.rendering/mediatype/)

```csharp
using System;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Use the MediaType enum (default value)
        MediaType media = default;
        Console.WriteLine($"MediaType value: {media}");
    }
}
```

## [Aspose.Svg.Rendering.GlyphInfo](https://reference.aspose.com/svg/net/aspose.svg.rendering/glyphinfo/offset/)

```csharp
using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load an SVG document
        using var document = new SVGDocument("input.svg");

        // Configure image rendering options (default PNG)
        var options = new ImageRenderingOptions();
        using var device = new ImageDevice(options, "output.png");

        // Render the SVG
        using var renderer = new SvgRenderer();
        renderer.Render(device, document);

        // Access GlyphInfo objects produced during rendering (if available)
        var textInfos = device.TextInfos; // TextInfo collection created internally
        foreach (var textInfo in textInfos)
        {
            foreach (var glyph in textInfo.GlyphInfos)
            {
                Console.WriteLine($"Glyph: {glyph.StringRepresentation}, Width: {glyph.Width}, Offset: {glyph.Offset}");
            }
        }
    }
}
```

## [Aspose.Svg.Rendering.DeviceTGraphicContextTRenderingOptions.PageWritingStrategyTGraphicContextTRenderingOptions](https://reference.aspose.com/svg/net/aspose.svg.rendering/device-2.pagewritingstrategy-2/)

```csharp
using System;
using Aspose.Svg.Rendering;

// Minimal concrete types satisfying the generic constraints
class MyGraphicContext : GraphicContext
{
    public MyGraphicContext() { }
}

class MyRenderingOptions : RenderingOptions
{
    public MyRenderingOptions() { }
}

class Program
{
    static void Main()
    {
        // Obtain the generic enum type using concrete type arguments
        Type enumType = typeof(PageWritingStrategy<MyGraphicContext, MyRenderingOptions>);
        Console.WriteLine($"Enum type: {enumType.FullName}");
    }
}
```

## [Aspose.Svg.Rendering.Device](https://reference.aspose.com/svg/net/aspose.svg.rendering/device/device/)

```csharp
using Aspose.Svg.Rendering;

public class MyDevice : Device
{
    // No additional implementation required.
}

class Program
{
    static void Main()
    {
        // Device is abstract, so we instantiate a derived class.
        var device = new MyDevice();
    }
}
```

## [Aspose.Svg.Rendering.BooleanPathOp](https://reference.aspose.com/svg/net/aspose.svg.rendering/booleanpathop/)

```csharp
using System;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Display the full name of the BooleanPathOp enum type
        Console.WriteLine(typeof(BooleanPathOp).FullName);
    }
}
```

## [Aspose.Svg.Rendering.AtPagePriority](https://reference.aspose.com/svg/net/aspose.svg.rendering/atpagepriority/)

```csharp
using System;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Retrieve and display the names of the AtPagePriority enum members
        var names = Enum.GetNames(typeof(AtPagePriority));
        Console.WriteLine("AtPagePriority members:");
        foreach (var name in names)
        {
            Console.WriteLine(name);
        }
    }
}
```

# Unknown.Namespace

## [Aspose.Svg.Rendering.IDevice](https://reference.aspose.com/svg/net/aspose.svg.rendering/idevice/graphiccontext/)

_No example available_

## [Aspose.Svg.Rendering.DeviceTGraphicContextTRenderingOptions.DeviceConfigurationTGraphicContextTRenderingOptions](https://reference.aspose.com/svg/net/aspose.svg.rendering/device-2.deviceconfiguration-2/deviceconfiguration/)

_No example available_

## [Aspose.Svg.Rendering.DeviceTGraphicContextTRenderingOptions](https://reference.aspose.com/svg/net/aspose.svg.rendering/device-2/configuration/)

_No example available_

# Aspose.Svg.Rendering.Pdf

## [Aspose.Svg.Rendering.Pdf.PdfRenderingOptions](https://reference.aspose.com/svg/net/aspose.svg.rendering.pdf/pdfrenderingoptions/documentinfo/)

```csharp
using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Load the SVG document
        using var document = new SVGDocument("input.svg");

        // Configure PDF rendering options
        var options = new PdfRenderingOptions
        {
            JpegQuality = 90,
            IsTaggedPdf = true
        };
        // Fit the output page to the SVG content
        options.PageSetup.Sizing = SizingType.FitContent;

        // Render to PDF
        using IDevice device = new PdfDevice(options, "output.pdf");
        document.RenderTo(device);
    }
}
```

## [Aspose.Svg.Rendering.Pdf.PdfDocumentInfo](https://reference.aspose.com/svg/net/aspose.svg.rendering.pdf/pdfdocumentinfo/author/)

```csharp
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // PdfDocumentInfo instances are created internally by the PDF rendering engine.
        // The following demonstrates the available properties (no instance creation).
        // PdfDocumentInfo info = /* obtained from rendering pipeline */;
        // info.Title = "Sample PDF";
        // info.Author = "John Doe";
        // info.Subject = "Demo";
        // info.Keywords = "Aspose, SVG, PDF";
        // info.CreationDate = DateTime.UtcNow;
    }
}
```

## [Aspose.Svg.Rendering.Pdf.PdfDevice.PdfGraphicContext](https://reference.aspose.com/svg/net/aspose.svg.rendering.pdf/pdfdevice.pdfgraphiccontext/pdfgraphiccontext/)

```csharp
using System;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Create a new PDF graphic context
        var graphicContext = new PdfDevice.PdfGraphicContext();
        Console.WriteLine("PdfGraphicContext instance created.");
    }
}
```

## [Aspose.Svg.Rendering.Pdf.PdfDevice](https://reference.aspose.com/svg/net/aspose.svg.rendering.pdf/pdfdevice/pdfdevice/)

```csharp
using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Load an SVG document
        using var document = new SVGDocument("input.svg");

        // Configure PDF rendering options
        var options = new PdfRenderingOptions();
        options.PageSetup.Sizing = SizingType.FitContent;

        // Create a PDF device and render
        using IDevice device = new PdfDevice(options, "output.pdf");
        document.RenderTo(device);
    }
}
```

## [Aspose.Svg.Rendering.Pdf.FormFieldBehaviour](https://reference.aspose.com/svg/net/aspose.svg.rendering.pdf/formfieldbehaviour/)

```csharp
using System;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Use the FormFieldBehaviour enum (default value)
        FormFieldBehaviour behaviour = default(FormFieldBehaviour);
        Console.WriteLine($"FormFieldBehaviour default value: {behaviour}");
    }
}
```

# Aspose.Svg.Rendering.Image

## [Aspose.Svg.Rendering.Image.ImageRenderingOptions](https://reference.aspose.com/svg/net/aspose.svg.rendering.image/imagerenderingoptions/compression/)

```csharp
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Configure image rendering options
        var options = new ImageRenderingOptions(ImageFormat.Png)
        {
            UseAntialiasing = true,
            BackgroundColor = Color.Transparent
        };
        // Page setup – fit the output to SVG content
        options.PageSetup.Sizing = SizingType.FitContent;
        // Text rendering options
        options.Text.UseHinting = true;

        // Load an SVG document (replace with your own file path)
        using var doc = new SVGDocument("sample.svg");

        // Render the SVG to a PNG file
        using var device = new ImageDevice(options, "output.png");
        doc.RenderTo(device);
    }
}
```

## [Aspose.Svg.Rendering.Image.ImageDevice.ImageGraphicContext](https://reference.aspose.com/svg/net/aspose.svg.rendering.image/imagedevice.imagegraphiccontext/imagegraphiccontext/)

```csharp
using System;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // ImageGraphicContext is an internal graphics context used by ImageDevice.
        // It cannot be instantiated directly; we can reference its type.
        Type contextType = typeof(ImageDevice.ImageGraphicContext);
        Console.WriteLine($"Graphics context type: {contextType.FullName}");
    }
}
```

## [Aspose.Svg.Rendering.Image.ImageDevice](https://reference.aspose.com/svg/net/aspose.svg.rendering.image/imagedevice/imagedevice/)

```csharp
using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load an existing SVG file
        var doc = new SVGDocument("input.svg");

        // Configure rendering options (default PNG format)
        var options = new ImageRenderingOptions();
        options.PageSetup.Sizing = SizingType.FitContent;
        options.Text.UseHinting = true;

        // Create an ImageDevice that writes to a PNG file
        using var device = new ImageDevice(options, "output.png");

        // Render the SVG document to the image device
        doc.RenderTo(device);
    }
}
```

## [Aspose.Svg.Rendering.Image.TextOptions](https://reference.aspose.com/svg/net/aspose.svg.rendering.image/textoptions/usehinting/)

```csharp
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        var options = new ImageRenderingOptions();
        options.Text.UseHinting = true;
        // The options can now be passed to an ImageDevice for rendering.
    }
}
```

## [Aspose.Svg.Rendering.Image.Compression](https://reference.aspose.com/svg/net/aspose.svg.rendering.image/compression/)

```csharp
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        var options = new ImageRenderingOptions(ImageFormat.Tiff)
        {
            Compression = Compression.LZW
        };
        // options can now be used with an ImageDevice for TIFF rendering
    }
}
```

## [Aspose.Svg.Rendering.Image.ImageFormat](https://reference.aspose.com/svg/net/aspose.svg.rendering.image/imageformat/)

```csharp
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with a valid path)
        using var document = new SVGDocument("input.svg");

        // Configure rendering options and specify the image format using the ImageFormat enum
        var options = new ImageRenderingOptions(ImageFormat.Png)
        {
            UseAntialiasing = true,
            BackgroundColor = System.Drawing.Color.Transparent
        };
        options.PageSetup.Sizing = SizingType.FitContent;
        options.Text.UseHinting = true;

        // Create an image device for PNG output
        using IDevice device = new ImageDevice(options, "output.png");

        // Render the SVG to the image
        document.RenderTo(device);
    }
}
```

# Aspose.Svg.Rendering.Pdf.Encryption

## [Aspose.Svg.Rendering.Pdf.Encryption.PdfEncryptionInfo](https://reference.aspose.com/svg/net/aspose.svg.rendering.pdf.encryption/pdfencryptioninfo/pdfencryptioninfo/)

```csharp
using System;
using Aspose.Svg.Rendering.Pdf.Encryption;
using Aspose.Svg.Rendering.Pdf; // for PdfPermissions and PdfEncryptionAlgorithm

class Program
{
    static void Main()
    {
        // Create encryption info with sample passwords and default permissions/algorithm
        var encryptionInfo = new PdfEncryptionInfo(
            userPassword: "user123",
            ownerPassword: "owner123",
            permissions: default(PdfPermissions),
            encryptionAlgorithm: default(PdfEncryptionAlgorithm));

        // Access properties
        Console.WriteLine($"UserPassword: {encryptionInfo.UserPassword}");
        Console.WriteLine($"OwnerPassword: {encryptionInfo.OwnerPassword}");
    }
}
```

## [Aspose.Svg.Rendering.Pdf.Encryption.PdfPermissions](https://reference.aspose.com/svg/net/aspose.svg.rendering.pdf.encryption/pdfpermissions/)

```csharp
using System;
using Aspose.Svg.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        // Use the PdfPermissions enum (default value)
        PdfPermissions permissions = default;
        Console.WriteLine($"PdfPermissions default value: {permissions}");
    }
}
```

## [Aspose.Svg.Rendering.Pdf.Encryption.PdfEncryptionAlgorithm](https://reference.aspose.com/svg/net/aspose.svg.rendering.pdf.encryption/pdfencryptionalgorithm/)

```csharp
using System;
using Aspose.Svg.Rendering.Pdf.Encryption;

class Program
{
    static void Main()
    {
        foreach (var name in Enum.GetNames(typeof(PdfEncryptionAlgorithm)))
        {
            Console.WriteLine(name);
        }
    }
}
```

# Aspose.Svg.Rendering.Fonts

## [Aspose.Svg.Rendering.Fonts.FontMatcher](https://reference.aspose.com/svg/net/aspose.svg.rendering.fonts/fontmatcher/matchfontfallback/)

```csharp
using System;
using Aspose.Svg.Rendering.Fonts;

public class MyFontMatcher : FontMatcher
{
    public override byte[] MatchFontFallback(FontMatchingProperties fontMatchingProperties, int charCode)
    {
        // Simple implementation: no fallback font available.
        return null;
    }
}

class Program
{
    static void Main()
    {
        FontMatcher matcher = new MyFontMatcher();
        // Example usage: attempt to match a fallback font for character code 65 ('A').
        byte[] result = matcher.MatchFontFallback(null, 65);
        Console.WriteLine(result == null ? "No fallback font" : "Fallback font found");
    }
}
```

## [Aspose.Svg.Rendering.Fonts.FontMatchingProperties](https://reference.aspose.com/svg/net/aspose.svg.rendering.fonts/fontmatchingproperties/fontstretch/)

```csharp
using System;
using System.Collections.Generic;
using Aspose.Svg.Rendering.Fonts;

class Program
{
    static void Main()
    {
        // Instances of FontMatchingProperties are created internally by the rendering engine.
        FontMatchingProperties props = null; // placeholder instance

        // If you had a valid instance, you could read its properties like this:
        // int weight = props.FontWeight;
        // string style = props.FontStyle;
        // IEnumerable<string> families = props.FontFamilies;
        // float stretch = props.FontStretch;

        Console.WriteLine("FontMatchingProperties provides read‑only font matching information.");
    }
}
```
