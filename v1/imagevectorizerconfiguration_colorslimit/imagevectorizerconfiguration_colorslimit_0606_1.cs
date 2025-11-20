using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // 1. Load a raster image (PNG, JPG, …) from disk.
        var rasterImagePath = @"C:\Images\photo.jpg";

        // 2. Create a configuration and set the colour‑limit.
        var cfg = new ImageVectorizerConfiguration
        {
            // Keep at most 8 colours – useful for logos or simple graphics.
            ColorsLimit = 8,

            // Optional: keep the default background (transparent white) and size limit.
            // BackgroundColor = System.Drawing.Color.Transparent,
            // ImageSizeLimit = 1800000
        };

        // 3. Initialise the vectorizer with the configuration.
        var vectorizer = new ImageVectorizer(cfg);

        // 4. Perform the vectorization – it returns an SVGDocument.
        SVGDocument svgDoc = vectorizer.Vectorize(rasterImagePath);

        // 5. Save the resulting SVG.
        var outSvgPath = @"C:\Images\photo_vectorized.svg";
        svgDoc.Save(outSvgPath);

        Console.WriteLine($"Vectorized SVG saved to: {outSvgPath}");
    }
}
