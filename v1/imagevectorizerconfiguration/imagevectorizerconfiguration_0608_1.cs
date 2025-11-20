using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a configuration and adjust a couple of options.
        var cfg = new ImageVectorizerConfiguration
        {
            // Reduce colour palette to 16 colours.
            ColorsLimit = 16,
            // Limit the source image area to 1 000 000 pixels (e.g. 1000×1000).
            ImageSizeLimit = 1_000_000,
            // Optional – set a solid white background.
            BackgroundColor = System.Drawing.Color.White
        };

        // 2️⃣ Initialise the vectorizer with the configuration.
        var vectorizer = new ImageVectorizer(cfg);

        // 3️⃣ Vectorize a raster image (PNG, JPG, GIF, BMP, …).
        //    You can also use the overload that accepts a Stream.
        SVGDocument svgDoc = vectorizer.Vectorize("sample-image.png");

        // 4️⃣ Save the resulting SVG.
        using (var outStream = File.Create("sample-image.svg"))
        {
            svgDoc.Save(outStream);
        }

        Console.WriteLine("Vectorization complete – SVG saved as sample-image.svg");
    }
}
