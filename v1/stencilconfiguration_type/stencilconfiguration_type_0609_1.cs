using System;
using System.Drawing;                     // for Color
using Aspose.Svg;                         // core namespace
using Aspose.Svg.ImageVectorization;      // vectorizer and configuration

class StencilDemo
{
    static void Main()
    {
        // 1️⃣  Create and configure the stencil
        var stencil = new StencilConfiguration
        {
            // Apply a mono‑colour stencil (all lines will be red)
            Type = StencilType.MonoColor,
            Color = Color.Red
        };

        // 2️⃣  Build the vectorizer configuration and plug the stencil in
        var vecConfig = new ImageVectorizerConfiguration
        {
            Stencil = stencil          // no stencil by default → we replace it
        };

        // 3️⃣  Load the SVG document
        var svgDoc = new SvgDocument("input.svg");

        // 4️⃣  Create the vectorizer with our configuration
        var vectorizer = new ImageVectorizer(svgDoc, vecConfig);

        // 5️⃣  Rasterise to a PNG file (200 × 200 pixels)
        vectorizer.Save("output.png", new Size(200, 200));
    }
}
