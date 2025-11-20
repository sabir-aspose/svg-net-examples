using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // 1. Create a configuration and set a custom size limit.
        var cfg = new ImageVectorizerConfiguration
        {
            // Allow images up to 1 200 000 pixels (e.g., 1000 × 1200).
            ImageSizeLimit = 1_200_000
        };

        // 2. Initialise the vectorizer with the configuration.
        var vectorizer = new ImageVectorizer(cfg);

        // 3. Vectorize a raster file (PNG, JPG, GIF, BMP, …).
        SVGDocument svgDoc = vectorizer.Vectorize("input.png");

        // 4. Save the resulting SVG.
        svgDoc.Save("output.svg");
    }
}
