using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;          // for Color

class Program
{
    static void Main()
    {
        // 1. Load the SVG document
        var svgDoc = new SvgDocument("input.svg");

        // 2. Create a stencil configuration – mono‑colour black lines
        var stencil = new StencilConfiguration
        {
            Type  = StencilType.MonoColor,   // apply a stencil effect
            Color = Color.Black              // colour of the stencil lines
        };

        // 3. Plug the stencil config into the vectorizer configuration
        var vecConfig = new ImageVectorizerConfiguration
        {
            Stencil = stencil                // enable the effect
        };

        // 4. Rasterise the SVG using the configuration
        var rasterizer = new ImageVectorizer(svgDoc, vecConfig);
        rasterizer.Save("output.png");       // PNG, BMP, etc. are supported
    }
}
