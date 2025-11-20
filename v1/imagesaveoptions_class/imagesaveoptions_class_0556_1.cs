using System.Drawing;                 // for Color
using Aspose.Svg;                     // core SVG API
using Aspose.Svg.Saving;              // ImageSaveOptions
using Aspose.Svg.Rendering.Image;    // ImageFormat enum

class Program
{
    static void Main()
    {
        // 1. Load an SVG file
        var doc = new SvgDocument("sample.svg");

        // 2. Create save options – we want a JPEG with a white background
        var saveOpts = new ImageSaveOptions(ImageFormat.Jpeg);
        saveOpts.BackgroundColor = Color.White;   // fill transparent areas
        saveOpts.HorizontalResolution = 300;      // 300 dpi
        saveOpts.Compression = Aspose.Svg.Saving.TiffCompression.Lzw; // (only for TIFF)

        // 3. Save the rasterised image
        doc.Save("output.jpg", saveOpts);

        System.Console.WriteLine("SVG rendered to JPEG.");
    }
}
