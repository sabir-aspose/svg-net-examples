using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;          // for the Color struct

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svgDoc = new SvgDocument("input.svg");

        // 2. Create a stencil configuration that draws all stencil lines in red
        var stencilCfg = new StencilConfiguration
        {
            // Use a single colour for the stencil lines
            Type  = StencilType.MonoColor,
            Color = new Color(255, 0, 0)   // red (R,G,B)
        };

        // 3. Attach the stencil configuration to the vectorizer settings
        var vectorizerCfg = new ImageVectorizerConfiguration
        {
            Stencil = stencilCfg          // enable the stencil effect
        };

        // 4. Vectorize the SVG to a raster image (PNG in this case)
        var vectorizer = new ImageVectorizer(svgDoc, vectorizerCfg);
        var bitmap = vectorizer.Vectorize();

        // 5. Save the result
        bitmap.Save("output.png");
    }
}
