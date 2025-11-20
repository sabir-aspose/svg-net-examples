using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a configuration and replace the default path builder
        var config = new ImageVectorizerConfiguration
        {
            // Use a Bézier‑based builder for smoother curves
            PathBuilder = new BezierPathBuilder()
        };

        // 2️⃣ Initialise the vectorizer with the custom configuration
        var vectorizer = new ImageVectorizer(config);

        // 3️⃣ Vectorize a raster image (PNG, JPG, …)
        string rasterPath = @"C:\Images\sample.png";
        SVGDocument svgDoc = vectorizer.Vectorize(rasterPath);

        // 4️⃣ (optional) Save the resulting SVG
        string outPath = @"C:\Images\sample_vectorized.svg";
        using (var outStream = File.Create(outPath))
        {
            svgDoc.Save(outStream);
        }

        Console.WriteLine("Vectorization completed.");
    }
}
