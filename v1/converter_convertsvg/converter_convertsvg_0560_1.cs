using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;   // contains ImageSaveOptions

class Program
{
    static void Main()
    {
        // 1. Input SVG file and desired output file
        string svgPath   = "sample.svg";
        string pngPath   = "sample.png";

        // 2. Create a default rendering configuration
        Configuration cfg = new Configuration();

        // 3. Create image‑specific save options (defaults produce PNG)
        ImageSaveOptions imgOpts = new ImageSaveOptions();

        // 4. Perform the conversion
        Converter.ConvertSVG(svgPath, cfg, imgOpts, pngPath);

        Console.WriteLine($"SVG has been converted to PNG: {pngPath}");
    }
}
