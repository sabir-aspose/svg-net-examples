using System;
using Aspose.Svg;                       // Core SVG types
using Aspose.Svg.ImageVectorization;    // StencilConfiguration & StencilType

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        var svgDocument = new SvgDocument("input.svg");

        // Create a stencil configuration and choose a type
        var stencilConfig = new StencilConfiguration
        {
            // Try MonoColor, Auto or None
            Type = StencilType.MonoColor
        };

        // (Optional) Show the selected value
        Console.WriteLine($"Stencil type set to: {stencilConfig.Type}");

        // The configuration can now be supplied to an ImageVectorizer, e.g.:
        // var vectorizer = new ImageVectorizer(svgDocument, stencilConfig);
        // vectorizer.Save("output.png");
    }
}
