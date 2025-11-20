using System;
using System.Drawing;                     // for Color
using Aspose.Svg;
using Aspose.Svg.Rendering.Xps;           // XpsRenderingOptions
using Aspose.Svg.Saving;                  // XpsSaveOptions

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument(@"input.svg");

        // Create rendering options and tweak a few settings
        var renderOpts = new XpsRenderingOptions
        {
            BackgroundColor = Color.LightGray,   // fill page background
            HorizontalResolution = 200,          // 200 dpi for raster images
            VerticalResolution = 200
        };

        // XpsSaveOptions inherits XpsRenderingOptions, so we can reuse it
        var saveOpts = new XpsSaveOptions();
        saveOpts.BackgroundColor = renderOpts.BackgroundColor;
        saveOpts.HorizontalResolution = renderOpts.HorizontalResolution;
        saveOpts.VerticalResolution = renderOpts.VerticalResolution;

        // Save the SVG as XPS using the options
        doc.Save(@"output.xps", saveOpts);

        Console.WriteLine("SVG has been rendered to XPS with custom options.");
    }
}
