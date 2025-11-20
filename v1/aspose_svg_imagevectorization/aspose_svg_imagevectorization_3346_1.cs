using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // 1. Path to the raster image you want to vectorize
        string rasterPath = @"C:\Images\sample.png";

        // 2. Optional: customise the vectorization (here we keep defaults)
        var config = new ImageVectorizerConfiguration
        {
            // Example of setting a background colour (optional)
            // BackgroundColor = System.Drawing.Color.White
        };

        // 3. Create the vectorizer with the configuration
        var vectorizer = new ImageVectorizer(config);

        // 4. Perform the vectorization – returns an SVGDocument
        SVGDocument svgDoc = vectorizer.Vectorize(rasterPath);

        // 5. Save the resulting SVG (SVGDocument inherits from Aspose.Svg.SVGDocument)
        string outSvg = @"C:\Images\sample_vectorized.svg";
        svgDoc.Save(outSvg);

        Console.WriteLine($"Vectorized SVG saved to: {outSvg}");
    }
}
