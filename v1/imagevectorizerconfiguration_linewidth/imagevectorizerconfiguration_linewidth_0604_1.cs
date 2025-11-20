using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // 1. Load the raster image (PNG, JPG, …) into a byte array.
        byte[] rasterBytes = File.ReadAllBytes("photo.jpg");

        // 2. Create a configuration and set the desired line width.
        var cfg = new ImageVectorizerConfiguration
        {
            // Thicker strokes – 3 times the default.
            LineWidth = 3.0f
        };

        // 3. Initialise the vectorizer with the configuration.
        var vectorizer = new ImageVectorizer(cfg);

        // 4. Perform vectorization – the result is an SVGDocument.
        SVGDocument svgDoc = vectorizer.Vectorize(rasterBytes);

        // 5. Save the SVG to a file.
        svgDoc.Save("photo_vectorized.svg");
    }
}
