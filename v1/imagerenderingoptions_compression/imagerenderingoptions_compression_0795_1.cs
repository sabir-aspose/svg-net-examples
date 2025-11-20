using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svgDoc = new SvgDocument("input.svg");

        // 2. Create rendering options for a TIFF image
        var saveOptions = new ImageSaveOptions(ImageFormat.Tiff);

        // 3. Choose a compression scheme (e.g., CCITT4)
        saveOptions.Compression = Compression.CCITT4;   // default would be LZW

        // 4. (optional) set resolution or background colour if needed
        // saveOptions.HorizontalResolution = 300;
        // saveOptions.BackgroundColor = System.Drawing.Color.White;

        // 5. Render and save the image
        svgDoc.Save("output.tiff", saveOptions);
    }
}
